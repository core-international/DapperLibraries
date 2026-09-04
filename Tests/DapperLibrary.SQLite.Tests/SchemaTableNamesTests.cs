using System.Data;
using System.Data.SQLite;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.SQLite.DbContexts;
using Xunit;

namespace DapperLibrary.SQLite.Tests;

/// <summary>
/// Functional coverage for <see cref="ISchema.TableNames"/>. Every test runs against a real, private
/// SQLite file so the table listing comes back from the provider's own "Tables" schema collection
/// rather than from a fake.
/// </summary>
public class SchemaTableNamesTests : IDisposable
{
    private readonly string _databaseFile =
        Path.Combine(Path.GetTempPath(), $"TableNames{Guid.NewGuid():N}.db");

    private SQLiteDapperContext CreateContext()
    {
        return new SQLiteDapperContext(new DapperConnectionStringSettings("ConnectionString",
            $"Data Source={_databaseFile}", typeof(SQLiteParameter).Namespace));
    }

    private static DataTable BuildTable(string tableName)
    {
        var dataTable = new DataTable(tableName);
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Description", typeof(string));
        dataTable.PrimaryKey = new[] { dataTable.Columns["Id"]! };
        return dataTable;
    }

    [Fact]
    public void TableNames_ReturnsEveryTableOfTheDatabase()
    {
        // Arrange
        using var context = CreateContext();
        context.Operations.SetData("create table Customers (Id integer primary key, Name text)");
        context.Operations.SetData("create table Orders (Id integer primary key, CustomerId integer)");

        // Act
        var tableNames = context.Schema.TableNames;

        // Assert
        Assert.Contains("Customers", tableNames);
        Assert.Contains("Orders", tableNames);
    }

    [Fact]
    public void TableNames_DoesNotReturnViews()
    {
        // Arrange
        using var context = CreateContext();
        context.Operations.SetData("create table Products (Id integer primary key, Price real)");
        context.Operations.SetData("create view CheapProducts as select * from Products where Price < 10");

        // Act
        var tableNames = context.Schema.TableNames;

        // Assert
        Assert.Contains("Products", tableNames);
        Assert.DoesNotContain("CheapProducts", tableNames);
    }

    [Fact]
    public void TableNames_OnAnEmptyDatabase_ReturnsNoUserTable()
    {
        // Arrange
        using var context = CreateContext();
        context.Operations.SetData("create table Seed (Id integer primary key)");
        context.Operations.SetData("drop table Seed");

        // Act
        var tableNames = context.Schema.TableNames;

        // Assert
        Assert.DoesNotContain("Seed", tableNames);
    }

    [Fact]
    public void TableNames_OnANamedConnection_ReturnsTheTablesOfThatConnection()
    {
        // Arrange
        using var context = CreateContext();
        context.Operations.SetData("create table Invoices (Id integer primary key, Total real)");

        // Act
        var tableNames = context["ConnectionString"].Schema.TableNames;

        // Assert
        Assert.Contains("Invoices", tableNames);
    }

    [Fact]
    public void TableNames_AfterTheLibraryCreatesATable_ReturnsTheNewTable()
    {
        // Arrange - read once so the listing is cached, then create a table through the library.
        using var context = CreateContext();
        context.Operations.SetData("create table Existing (Id integer primary key)");
        var before = context.Schema.TableNames;
        Assert.Contains("Existing", before);
        Assert.DoesNotContain("Added", before);

        context.CreateDataTableIfNotExists(BuildTable("Added"));

        // Act
        var after = context.Schema.TableNames;

        // Assert
        Assert.Contains("Added", after);
    }

    [Fact]
    public void TableNames_AfterTheLibraryDropsATable_NoLongerReturnsIt()
    {
        // Arrange - read once so the listing is cached, then drop the table through the library.
        using var context = CreateContext();
        context.CreateDataTableIfNotExists(BuildTable("Removable"));
        Assert.Contains("Removable", context.Schema.TableNames);

        context.DropTableIfExists("Removable");

        // Act
        var tableNames = context.Schema.TableNames;

        // Assert
        Assert.DoesNotContain("Removable", tableNames);
    }

    public void Dispose()
    {
        SQLiteConnection.ClearAllPools();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        try
        {
            if (File.Exists(_databaseFile))
            {
                File.Delete(_databaseFile);
            }
        }
        catch (IOException)
        {
            // The file is only scratch space for the test run; leaving it behind is harmless.
        }
    }
}
