using System.Data;
using DapperLibrary.Extensions.Archive.Archiving;
using DapperLibrary.Extensions.Archive.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Extensions.Archive.Tests;

/// <summary>
/// Functional coverage for <c>CreateOrEmptyTable</c>, the entry point the archive workflow is built
/// on: it creates the table when it is missing, and otherwise optionally archives and empties it.
/// The returned string is the statement that was executed, which is what callers log.
/// </summary>
[Collection("Non-Parallel Collection")]
public class CreateOrEmptyTableExtensionTests
{
    private static ArchiveSetting Settings(bool enabled = true)
    {
        return new ArchiveSetting("Tmp_", "Arch_", enabled, new PrimaryKeysForNamedColumns("Id"));
    }

    private static DataTable ProductsTable()
    {
        var table = new DataTable("Products");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.PrimaryKey = new[] { table.Columns["Id"]! };
        return table;
    }

    private static void CreateProductsWithTwoRows(ArchiveTestDatabase db)
    {
        db.Execute("create table Products (Id integer not null, Name text, primary key (Id))");
        db.Execute("insert into Products (Id, Name) values (1, 'Hammer')");
        db.Execute("insert into Products (Id, Name) values (2, 'Nail')");
    }

    [Fact]
    public async Task CreateOrEmptyTableAsync_WhenTheTableIsMissing_CreatesItAndReturnsTheCreateStatement()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();

        // Act
        var sql = await db.Connection.CreateOrEmptyTableAsync(ProductsTable(), 50, false, Settings(), null, 100);

        // Assert
        Assert.True(db.TableExists("Products"));
        Assert.Equal(0, db.CountRows("Products"));
        Assert.Contains("Products", sql);
        Assert.Equal(new[] { "Id", "Name" }, db.Context.Schema.ColumnNames["Products"]);
    }

    [Fact]
    public async Task CreateOrEmptyTableAsync_WhenTheTableExistsAndEmptyingIsNotAsked_KeepsTheRows()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        CreateProductsWithTwoRows(db);

        // Act
        var sql = await db.Connection.CreateOrEmptyTableAsync(ProductsTable(), 50, false, Settings(), null, 100);

        // Assert - nothing ran, so there is no statement to report.
        Assert.Equal(string.Empty, sql);
        Assert.Equal(2, db.CountRows("Products"));
    }

    [Fact]
    public async Task CreateOrEmptyTableAsync_WhenEmptyingIsAsked_DeletesEveryRow()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        CreateProductsWithTwoRows(db);

        // Act
        var sql = await db.Connection.CreateOrEmptyTableAsync(ProductsTable(), 50, true, Settings(), null, 100);

        // Assert
        Assert.Equal(0, db.CountRows("Products"));
        Assert.Contains("delete", sql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateOrEmptyTableAsync_WithAWhereClause_DeletesOnlyTheMatchingRows()
    {
        // Arrange - the where clause carries a positional placeholder, so this also proves the value
        // travels as a parameter rather than being interpolated into the statement.
        using var db = new ArchiveTestDatabase();
        CreateProductsWithTwoRows(db);

        // Act
        await db.Connection.CreateOrEmptyTableAsync(ProductsTable(), 50, true, "Id = {0}",
            new object[] { 2 }, Settings(), null, 100);

        // Assert
        Assert.Equal(1, db.CountRows("Products"));
        Assert.Equal(1, Convert.ToInt32(db.Read("Products", "Id").Rows[0]["Id"]));
    }

    [Fact]
    public async Task CreateOrEmptyTableAsync_WithAnArchiver_ArchivesTheRowsBeforeDeletingThem()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        CreateProductsWithTwoRows(db);

        // Act
        await db.Connection.CreateOrEmptyTableAsync(ProductsTable(), 50, true, Settings(),
            new TableArchiver(), 100);

        // Assert - the rows left the original table but survive in the archive.
        Assert.Equal(0, db.CountRows("Products"));
        Assert.Equal(2, db.CountRows("Arch_Products"));
    }

    [Fact]
    public async Task CreateOrEmptyTableAsync_WithAnArchiverButArchivingDisabled_EmptiesWithoutArchiving()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        CreateProductsWithTwoRows(db);

        // Act
        await db.Connection.CreateOrEmptyTableAsync(ProductsTable(), 50, true, Settings(enabled: false),
            new TableArchiver(), 100);

        // Assert
        Assert.Equal(0, db.CountRows("Products"));
        Assert.False(db.TableExists("Arch_Products"));
    }

    [Fact]
    public void CreateOrEmptyTable_TheSynchronousOverload_CreatesTheTableToo()
    {
        // Arrange - the sync overloads run the async body on the context's runner, so they are worth
        // exercising separately from the async ones.
        using var db = new ArchiveTestDatabase();

        // Act
        var sql = db.Connection.CreateOrEmptyTable(ProductsTable(), 50, false, Settings(), null, 100);

        // Assert
        Assert.True(db.TableExists("Products"));
        Assert.Contains("Products", sql);
    }

    [Fact]
    public void CreateOrEmptyTable_OnTheDefaultConnection_TargetsTheSameDatabase()
    {
        // Arrange - the IDapperContext overloads forward to the context's read connection.
        using var db = new ArchiveTestDatabase();

        // Act
        db.Context.CreateOrEmptyTable(ProductsTable(), 50, false, Settings(), null, 100);

        // Assert
        Assert.True(db.TableExists("Products"));
    }
}
