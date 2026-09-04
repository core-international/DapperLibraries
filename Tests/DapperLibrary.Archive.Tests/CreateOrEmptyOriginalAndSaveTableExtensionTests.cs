using System.Data;
using DapperLibrary.Extensions.Archive.Archiving;
using DapperLibrary.Extensions.Archive.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Extensions.Archive.Tests;

/// <summary>
/// Functional coverage for <c>CreateOrEmptyOriginalAndSaveTable</c> and its
/// <c>CreateOrEmptyOriginalAndSaveDataTable</c> sibling - the layer that copies the caller's table,
/// re-marks every row as an insert, prepares the destination and writes. The caller's own
/// <see cref="DataTable"/> must come back unmodified apart from the documented name suffix.
/// </summary>
[Collection("Non-Parallel Collection")]
public class CreateOrEmptyOriginalAndSaveTableExtensionTests
{
    private static ArchiveSetting Settings(bool enabled = true)
    {
        return new ArchiveSetting("Tmp_", "Arch_", enabled, new PrimaryKeysForNamedColumns("Id"));
    }

    private static DataTable ProductsWithTwoRows()
    {
        var table = new DataTable("Products");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.PrimaryKey = new[] { table.Columns["Id"]! };
        table.Rows.Add(1, "Hammer");
        table.Rows.Add(2, "Nail");
        return table;
    }

    [Fact]
    public async Task CreateOrEmptyOriginalAndSaveTableAsync_CreatesTheTableAndReturnsTheCreateStatement()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();

        // Act
        var (affectedRows, sqlStatement) = await db.Connection.CreateOrEmptyOriginalAndSaveTableAsync(
            ProductsWithTwoRows(), ConflictOption.OverwriteChanges, 50, false, Settings(), null, 100);

        // Assert - the statement reported back is the one that prepared the table.
        Assert.Equal(2, affectedRows);
        Assert.Contains("Products", sqlStatement);
        Assert.Equal(2, db.CountRows("Products"));
    }

    [Fact]
    public async Task CreateOrEmptyOriginalAndSaveTableAsync_AppendsToATableThatAlreadyHasRows()
    {
        // Arrange - without emptying, the save adds to what is already there.
        using var db = new ArchiveTestDatabase();
        db.Execute("create table Products (Id integer not null, Name text, primary key (Id))");
        db.Execute("insert into Products (Id, Name) values (9, 'Existing')");

        // Act
        await db.Connection.CreateOrEmptyOriginalAndSaveTableAsync(ProductsWithTwoRows(),
            ConflictOption.OverwriteChanges, 50, false, Settings(), null, 100);

        // Assert
        Assert.Equal(3, db.CountRows("Products"));
    }

    [Fact]
    public async Task CreateOrEmptyOriginalAndSaveTableAsync_LeavesTheCallersTableUnmodified()
    {
        // Arrange - the save works on a clone, so the caller can keep using the table it passed in.
        using var db = new ArchiveTestDatabase();
        var table = ProductsWithTwoRows();

        // Act
        await db.Connection.CreateOrEmptyOriginalAndSaveTableAsync(table,
            ConflictOption.OverwriteChanges, 50, false, Settings(), null, 100);

        // Assert
        Assert.Equal("Products", table.TableName);
        Assert.Equal(2, table.Rows.Count);
    }

    [Fact]
    public async Task CreateOrEmptyOriginalAndSaveTableAsync_WithADateSuffix_RenamesTheCallersTable()
    {
        // Arrange - the suffix is applied to the caller's table before the clone is taken, which is
        // how the caller learns the name the rows were written under.
        using var db = new ArchiveTestDatabase();
        var table = ProductsWithTwoRows();

        // Act
        await db.Connection.CreateOrEmptyOriginalAndSaveTableAsync(table,
            ConflictOption.OverwriteChanges, 50, false, Settings(), null, 100, addDateSuffix: true);

        // Assert
        Assert.StartsWith("Products", table.TableName);
        Assert.True(table.TableName.Length > "Products".Length);
        Assert.Equal(2, db.CountRows(table.TableName));
    }

    [Fact]
    public async Task CreateOrEmptyOriginalAndSaveTableAsync_WithAWhereClause_EmptiesOnlyTheMatchingRows()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        db.Execute("create table Products (Id integer not null, Name text, primary key (Id))");
        db.Execute("insert into Products (Id, Name) values (8, 'Keep')");
        db.Execute("insert into Products (Id, Name) values (9, 'Drop')");

        // Act
        await db.Connection.CreateOrEmptyOriginalAndSaveTableAsync(ProductsWithTwoRows(),
            ConflictOption.OverwriteChanges, 50, true, "Id = {0}", new object[] { 9 }, Settings(),
            null, 100);

        // Assert - row 8 survived the emptying, row 9 did not, and the two new rows were added.
        Assert.Equal(3, db.CountRows("Products"));
        Assert.False(db.TableExists("Arch_Products"));
    }

    [Fact]
    public void CreateOrEmptyOriginalAndSaveTable_TheSynchronousOverload_WritesTheRows()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();

        // Act
        var (affectedRows, _) = db.Connection.CreateOrEmptyOriginalAndSaveTable(ProductsWithTwoRows(),
            ConflictOption.OverwriteChanges, 50, false, Settings(), null, 100);

        // Assert
        Assert.Equal(2, affectedRows);
        Assert.Equal(2, db.CountRows("Products"));
    }

    [Fact]
    public void CreateOrEmptyOriginalAndSaveDataTable_WritesTheRowsThroughTheNamedConnection()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();

        // Act
        var (affectedRows, _) = db.Connection.CreateOrEmptyOriginalAndSaveDataTable(
            ProductsWithTwoRows(), ConflictOption.OverwriteChanges, 50, false, Settings(), null, 100);

        // Assert
        Assert.Equal(2, affectedRows);
        Assert.Equal(2, db.CountRows("Products"));
    }

    [Fact]
    public void CreateOrEmptyOriginalAndSaveDataTable_OnTheDefaultConnection_WritesTheRows()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();

        // Act
        var (affectedRows, _) = db.Context.CreateOrEmptyOriginalAndSaveDataTable(ProductsWithTwoRows(),
            ConflictOption.OverwriteChanges, 50, false, Settings(), null, 100);

        // Assert
        Assert.Equal(2, affectedRows);
        Assert.Equal(2, db.CountRows("Products"));
    }

    [Fact]
    public void CreateOrEmptyDatabaseTable_PreparesTheTableWithoutWritingRows()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();

        // Act
        var sql = db.Connection.CreateOrEmptyDatabaseTable(ArchiveTestDatabase.ConnectionStringName,
            ProductsWithTwoRows(), 50, false, Settings(), null, 100);

        // Assert - this overload only reaches CreateOrEmptyTable, so the table exists but is empty.
        Assert.True(db.TableExists("Products"));
        Assert.Equal(0, db.CountRows("Products"));
        Assert.Contains("Products", sql);
    }

    [Fact]
    public async Task CreateOrEmptyOriginalAndSaveTableAsync_OnTheDefaultConnection_WritesTheRows()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();

        // Act
        var (affectedRows, _) = await db.Context.CreateOrEmptyOriginalAndSaveTableAsync(
            ProductsWithTwoRows(), ConflictOption.OverwriteChanges, 50, false, Settings(), null, 100);

        // Assert
        Assert.Equal(2, affectedRows);
        Assert.Equal(2, db.CountRows("Products"));
    }

    [Fact]
    public async Task CreateOrEmptyOriginalAndSaveTableAsync_WithEmptyingAndAnArchiver_MovesTheOldRowsToTheArchive()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        db.Execute("create table Products (Id integer not null, Name text, primary key (Id))");
        db.Execute("insert into Products (Id, Name) values (9, 'Old')");

        // Act
        await db.Connection.CreateOrEmptyOriginalAndSaveTableAsync(ProductsWithTwoRows(),
            ConflictOption.OverwriteChanges, 50, true, Settings(), new TableArchiver(), 100);

        // Assert
        Assert.Equal(2, db.CountRows("Products"));
        Assert.Equal(1, db.CountRows("Arch_Products"));
    }
}
