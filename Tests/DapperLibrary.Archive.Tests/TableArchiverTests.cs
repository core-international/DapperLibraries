using DapperLibrary.Extensions.Archive.Archiving;
using DapperLibrary.Extensions.Archive.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Extensions.Archive.Tests;

/// <summary>
/// Functional coverage for <see cref="TableArchiver"/>. Archiving copies the current contents of a
/// table into a sibling table whose name carries the "archived" prefix, creating that table on the
/// first run and replacing - never duplicating - rows whose keys it already holds. Every assertion
/// reads the resulting SQLite database back.
/// </summary>
[Collection("Non-Parallel Collection")]
public class TableArchiverTests
{
    private const string PrefixToArchive = "Tmp_";
    private const string PrefixArchived = "Arch_";

    private static ArchiveSetting Settings(PrimaryKeysForNamedColumns keys, bool enabled = true)
    {
        return new ArchiveSetting(PrefixToArchive, PrefixArchived, enabled, keys);
    }

    private static void CreateOrdersWithTwoRows(ArchiveTestDatabase db, string tableName = "Orders")
    {
        db.Execute($"create table {tableName} (Id integer not null, Customer text, primary key (Id))");
        db.Execute($"insert into {tableName} (Id, Customer) values (1, 'Alice')");
        db.Execute($"insert into {tableName} (Id, Customer) values (2, 'Bob')");
    }

    [Fact]
    public async Task ArchiveOldTableAsync_CopiesEveryRowIntoThePrefixedArchiveTable()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        CreateOrdersWithTwoRows(db);

        // Act
        await new TableArchiver().ArchiveOldTableAsync(db.Connection, "Orders",
            Settings(new PrimaryKeysForNamedColumns("Id")), 50, 100);

        // Assert
        Assert.True(db.TableExists("Arch_Orders"));
        var archived = db.Read("Arch_Orders", "Id");
        Assert.Equal(2, archived.Rows.Count);
        Assert.Equal("Alice", archived.Rows[0]["Customer"]);
        Assert.Equal("Bob", archived.Rows[1]["Customer"]);
    }

    [Fact]
    public async Task ArchiveOldTableAsync_LeavesTheSourceTableUntouched()
    {
        // Arrange - archiving copies; emptying the original is a separate decision taken by
        // CreateOrEmptyTable, so the archiver on its own must not lose rows.
        using var db = new ArchiveTestDatabase();
        CreateOrdersWithTwoRows(db);

        // Act
        await new TableArchiver().ArchiveOldTableAsync(db.Connection, "Orders",
            Settings(new PrimaryKeysForNamedColumns("Id")), 50, 100);

        // Assert
        Assert.Equal(2, db.CountRows("Orders"));
    }

    [Fact]
    public async Task ArchiveOldTableAsync_WhenArchivingIsDisabled_WritesNothing()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        CreateOrdersWithTwoRows(db);

        // Act
        await new TableArchiver().ArchiveOldTableAsync(db.Connection, "Orders",
            Settings(new PrimaryKeysForNamedColumns("Id"), enabled: false), 50, 100);

        // Assert
        Assert.False(db.TableExists("Arch_Orders"));
    }

    [Fact]
    public async Task ArchiveOldTableAsync_ForATableThatIsAlreadyAnArchive_WritesNothing()
    {
        // Arrange - without this guard a second pass would archive the archive, and the prefix
        // would keep growing on every run.
        using var db = new ArchiveTestDatabase();
        CreateOrdersWithTwoRows(db, "Arch_Orders");

        // Act
        await new TableArchiver().ArchiveOldTableAsync(db.Connection, "Arch_Orders",
            Settings(new PrimaryKeysForNamedColumns("Id")), 50, 100);

        // Assert
        Assert.False(db.TableExists("Arch_Arch_Orders"));
    }

    [Fact]
    public async Task ArchiveOldTableAsync_ForATableStillWaitingToBeArchived_WritesNothing()
    {
        // Arrange - the "to archive" prefix marks staging tables, which are not themselves archived.
        using var db = new ArchiveTestDatabase();
        CreateOrdersWithTwoRows(db, "Tmp_Orders");

        // Act
        await new TableArchiver().ArchiveOldTableAsync(db.Connection, "Tmp_Orders",
            Settings(new PrimaryKeysForNamedColumns("Id")), 50, 100);

        // Assert
        Assert.False(db.TableExists("Arch_Tmp_Orders"));
    }

    [Fact]
    public async Task ArchiveOldTableAsync_RunTwice_ReplacesTheRowsItAlreadyHeldInsteadOfDuplicatingThem()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        CreateOrdersWithTwoRows(db);
        var archiver = new TableArchiver();
        var settings = Settings(new PrimaryKeysForNamedColumns("Id"));
        await archiver.ArchiveOldTableAsync(db.Connection, "Orders", settings, 50, 100);

        db.Execute("update Orders set Customer = 'Alice Cooper' where Id = 1");
        db.Execute("insert into Orders (Id, Customer) values (3, 'Carol')");

        // Act
        await archiver.ArchiveOldTableAsync(db.Connection, "Orders", settings, 50, 100);

        // Assert - three keys, three rows, and the changed row carries its new value.
        var archived = db.Read("Arch_Orders", "Id");
        Assert.Equal(3, archived.Rows.Count);
        Assert.Equal("Alice Cooper", archived.Rows[0]["Customer"]);
    }

    [Fact]
    public async Task ArchiveOldTableAsync_WithAnExtraKeyColumn_KeepsEveryVersionOfARow()
    {
        // Arrange - the extra columns widen the archive's key, which is what turns the archive from
        // a snapshot into a history: the same Id archived at two different times is two rows.
        using var db = new ArchiveTestDatabase();
        db.Execute("create table Orders (Id integer not null, Customer text, ModifiedOn text not null)");
        db.Execute("insert into Orders (Id, Customer, ModifiedOn) values (1, 'Alice', '2024-01-01')");
        var archiver = new TableArchiver();
        var settings = Settings(new PrimaryKeysForNamedColumns("Id"));
        await archiver.ArchiveOldTableAsync(db.Connection, "Orders", settings, 50, 100, "ModifiedOn");

        db.Execute("update Orders set Customer = 'Alice Cooper', ModifiedOn = '2024-02-01' where Id = 1");

        // Act
        await archiver.ArchiveOldTableAsync(db.Connection, "Orders", settings, 50, 100, "ModifiedOn");

        // Assert
        var archived = db.Read("Arch_Orders", "ModifiedOn");
        Assert.Equal(2, archived.Rows.Count);
        Assert.Equal("Alice", archived.Rows[0]["Customer"]);
        Assert.Equal("Alice Cooper", archived.Rows[1]["Customer"]);
    }

    [Fact]
    public async Task ArchiveOldTableAsync_AsksTheConfiguredHookForTheKeysOfTheArchiveTable()
    {
        // Arrange - the keys are resolved for the archive table by its archived name, because that
        // is the table the delete-then-insert pass is keyed on.
        using var db = new ArchiveTestDatabase();
        CreateOrdersWithTwoRows(db);
        var keys = new PrimaryKeysForNamedColumns("Id");

        // Act
        await new TableArchiver().ArchiveOldTableAsync(db.Connection, "Orders", Settings(keys), 50, 100);

        // Assert
        Assert.Contains("Arch_Orders", keys.TablesSeen);
    }

    [Fact]
    public async Task CreateArchiveTableIfNotExists_CreatesAnEmptyTableWithTheSameColumns()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        CreateOrdersWithTwoRows(db);

        // Act
        await new TableArchiver().CreateArchiveTableIfNotExists(db.Connection, "Orders",
            Settings(new PrimaryKeysForNamedColumns("Id")), 50);

        // Assert - the shape is copied, the rows are not.
        Assert.True(db.TableExists("Arch_Orders"));
        Assert.Equal(0, db.CountRows("Arch_Orders"));
        Assert.Equal(new[] { "Id", "Customer" }, db.Context.Schema.ColumnNames["Arch_Orders"]);
    }

    [Fact]
    public async Task CreateArchiveTableIfNotExists_WhenTheArchiveTableAlreadyExists_KeepsItsRows()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        CreateOrdersWithTwoRows(db);
        db.Execute("create table Arch_Orders (Id integer not null, Customer text, primary key (Id))");
        db.Execute("insert into Arch_Orders (Id, Customer) values (9, 'Historic')");

        // Act
        await new TableArchiver().CreateArchiveTableIfNotExists(db.Connection, "Orders",
            Settings(new PrimaryKeysForNamedColumns("Id")), 50);

        // Assert
        Assert.Equal(1, db.CountRows("Arch_Orders"));
    }

    [Fact]
    public async Task CreateArchiveTableIfNotExists_ForATableThatIsAlreadyAnArchive_WritesNothing()
    {
        // Arrange
        using var db = new ArchiveTestDatabase();
        CreateOrdersWithTwoRows(db, "Arch_Orders");

        // Act
        await new TableArchiver().CreateArchiveTableIfNotExists(db.Connection, "Arch_Orders",
            Settings(new PrimaryKeysForNamedColumns("Id")), 50);

        // Assert
        Assert.False(db.TableExists("Arch_Arch_Orders"));
    }
}
