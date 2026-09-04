using System.Data;
using DapperLibrary.Extensions.Archive.Archiving;
using DapperLibrary.Extensions.Archive.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Extensions.Archive.Tests;

/// <summary>
/// Functional coverage for the save surface of the archive library: <c>SaveDataTable</c> and
/// <c>SaveDataSet</c> create the destination table when it is missing, optionally archive and empty
/// it first, run the row pre-processor, and then write the rows. Each test reads the database back.
/// </summary>
[Collection("Non-Parallel Collection")]
public class SaveDataTableExtensionTests
{
    private static ArchiveSetting Settings(bool enabled = true)
    {
        return new ArchiveSetting("Tmp_", "Arch_", enabled, new PrimaryKeysForNamedColumns("Id"));
    }

    private static DataTable ProductsWithTwoRows(string tableName = "Products")
    {
        var table = new DataTable(tableName);
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.PrimaryKey = new[] { table.Columns["Id"]! };
        table.Rows.Add(1, "Hammer");
        table.Rows.Add(2, "Nail");
        return table;
    }

    [Fact]
    public async Task SaveDataTableAsync_CreatesTheTableAndWritesEveryRow()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();

        // Act
        var saved = await db.Connection.SaveDataTableAsync(ProductsWithTwoRows(), null, 50, false,
            Settings(), null, 100);

        // Assert
        Assert.Equal(2, saved.AffectedRows);
        Assert.Equal(2, db.CountRows("Products"));
        Assert.Equal("Hammer", db.Read("Products", "Id").Rows[0]["Name"]);
    }

    [Fact]
    public async Task SaveDataTableAsync_WithARowPreProcessor_WritesTheRewrittenValues()
    {
        // Arrange - the hook runs after the table is prepared but before the rows are written, so
        // whatever it puts in the rows is what the database must end up holding.
        using var db = new ArchiveTestDatabase();
        var preProcessor = new RecordingRowPreProcessor("Name", value => $"{value}!");

        // Act
        await db.Connection.SaveDataTableAsync(ProductsWithTwoRows(), preProcessor, 50, false,
            Settings(), null, 100);

        // Assert
        Assert.Equal(1, preProcessor.Invocations);
        Assert.Equal(ArchiveTestDatabase.ConnectionStringName, preProcessor.LastConnectionStringName);
        Assert.Equal("Hammer!", db.Read("Products", "Id").Rows[0]["Name"]);
    }

    [Fact]
    public async Task SaveDataTableAsync_WithoutARowPreProcessor_StillWritesTheRows()
    {
        // Arrange - the pre-processor is optional, and skipping it must not skip the save.
        using var db = new ArchiveTestDatabase();

        // Act
        await db.Connection.SaveDataTableAsync(ProductsWithTwoRows(), null, 50, false, Settings(),
            null, 100);

        // Assert
        Assert.Equal(2, db.CountRows("Products"));
    }

    [Fact]
    public async Task SaveDataTableAsync_WithEmptyingAndAnArchiver_ArchivesTheOldRowsAndKeepsOnlyTheNewOnes()
    {
        // Arrange - this is the whole workflow in one call: yesterday's rows move to the archive and
        // today's rows replace them in the live table.
        using var db = new ArchiveTestDatabase();
        db.Execute("create table Products (Id integer not null, Name text, primary key (Id))");
        db.Execute("insert into Products (Id, Name) values (7, 'Yesterday')");

        // Act
        await db.Connection.SaveDataTableAsync(ProductsWithTwoRows(), null, 50, true, Settings(),
            new TableArchiver(), 100);

        // Assert
        Assert.Equal(2, db.CountRows("Products"));
        Assert.Equal(1, db.CountRows("Arch_Products"));
        Assert.Equal(7, Convert.ToInt32(db.Read("Arch_Products", "Id").Rows[0]["Id"]));
    }

    [Fact]
    public async Task SaveDataTableAsync_WithADateSuffix_WritesToATableNamedAfterTheMoment()
    {
        // Arrange - the suffix is how callers keep one table per run instead of overwriting.
        using var db = new ArchiveTestDatabase();

        // Act
        await db.Connection.SaveDataTableAsync(ProductsWithTwoRows(), null, 50, false, Settings(),
            null, 100, addDateSuffix: true);

        // Assert
        var suffixed = db.Context.Schema.TableNames
            .Where(name => name.StartsWith("Products") && name.Length > "Products".Length)
            .ToArray();
        Assert.Single(suffixed);
        Assert.Equal(2, db.CountRows(suffixed[0]));
        Assert.False(db.TableExists("Products"));
    }

    [Fact]
    public void SaveDataTable_TheSynchronousOverload_WritesTheRowsToo()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();

        // Act
        var saved = db.Connection.SaveDataTable(ProductsWithTwoRows(), null, 50, false, Settings(),
            null, 100);

        // Assert
        Assert.Equal(2, saved.AffectedRows);
        Assert.Equal(2, db.CountRows("Products"));
    }

    [Fact]
    public void SaveDataTable_OnTheDefaultConnection_WritesToTheSameDatabase()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();

        // Act
        db.Context.SaveDataTable(ProductsWithTwoRows(), null, 50, false, Settings(), null, 100);

        // Assert
        Assert.Equal(2, db.CountRows("Products"));
    }

    [Fact]
    public async Task SaveDataSetAsync_WritesEveryTableOfTheSetAndSumsTheAffectedRows()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        var dataSet = new DataSet();
        dataSet.Tables.Add(ProductsWithTwoRows());
        dataSet.Tables.Add(ProductsWithTwoRows("Spares"));

        // Act
        var (affectedRows, statements) = await db.Connection.SaveDataSetAsync(dataSet, null, 50,
            Settings(), null, false, 100);

        // Assert
        Assert.Equal(4, affectedRows);
        Assert.Equal(2, statements.Length);
        Assert.Equal(2, db.CountRows("Products"));
        Assert.Equal(2, db.CountRows("Spares"));
    }

    [Fact]
    public async Task SaveDataSetAsync_ForAnEmptySet_WritesNothingAndReportsNoRows()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();

        // Act
        var (affectedRows, statements) = await db.Connection.SaveDataSetAsync(new DataSet(), null, 50,
            Settings(), null, false, 100);

        // Assert
        Assert.Equal(0, affectedRows);
        Assert.Empty(statements);
    }

    [Fact]
    public void SaveDataSet_OnTheDefaultConnection_WritesEveryTable()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        var dataSet = new DataSet();
        dataSet.Tables.Add(ProductsWithTwoRows());
        dataSet.Tables.Add(ProductsWithTwoRows("Spares"));

        // Act
        var (affectedRows, _) = db.Context.SaveDataSet(dataSet, null, 50, Settings(), null, false, 100);

        // Assert
        Assert.Equal(4, affectedRows);
        Assert.Equal(2, db.CountRows("Spares"));
    }
}
