using System.Data.SQLite;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.SQLite.DbContexts;
using Xunit;

namespace DapperLibrary.SQLite.Tests;

/// <summary>
/// Functional coverage for the schema listings that read the provider's own metadata collections:
/// ViewNames, ProcedureNames, IndexNames, ViewColumnNames and IndexColumnNames. Everything runs
/// against a real, private SQLite file, so the answers come from the provider rather than a fake.
/// SQLite has no stored procedures, which makes it the right engine to pin down what the procedure
/// listings do on an engine that does not support them.
/// </summary>
public class SchemaMetadataTests : IDisposable
{
    private readonly string _databaseFile =
        Path.Combine(Path.GetTempPath(), $"SchemaMetadata{Guid.NewGuid():N}.db");

    private SQLiteDapperContext CreateContext()
    {
        return new SQLiteDapperContext(new DapperConnectionStringSettings("ConnectionString",
            $"Data Source={_databaseFile}", typeof(SQLiteParameter).Namespace));
    }

    [Fact]
    public void ViewNames_ReturnsTheViewsAndNotTheTables()
    {
        // Arrange
        using var context = CreateContext();
        context.Operations.SetData("create table Products (Id integer primary key, Price real)");
        context.Operations.SetData("create view CheapProducts as select * from Products where Price < 10");
        context.Operations.SetData("create view DearProducts as select * from Products where Price >= 10");

        // Act
        var viewNames = context.Schema.ViewNames;

        // Assert
        Assert.Contains("CheapProducts", viewNames);
        Assert.Contains("DearProducts", viewNames);
        Assert.DoesNotContain("Products", viewNames);
    }

    [Fact]
    public void ViewNames_OnANamedConnection_ReturnsTheViewsOfThatConnection()
    {
        // Arrange
        using var context = CreateContext();
        context.Operations.SetData("create table Invoices (Id integer primary key, Total real)");
        context.Operations.SetData("create view PaidInvoices as select * from Invoices where Total > 0");

        // Act
        var viewNames = context["ConnectionString"].Schema.ViewNames;

        // Assert
        Assert.Contains("PaidInvoices", viewNames);
    }

    [Fact]
    public void ViewColumnNames_ReturnsTheColumnsOfTheViewInOrder()
    {
        // Arrange - the view renames and reorders the underlying columns, so a result that merely
        // echoed the base table would not match.
        using var context = CreateContext();
        context.Operations.SetData("create table Orders (Id integer primary key, Placed text, Total real)");
        context.Operations.SetData(
            "create view OrderSummary as select Total as Amount, Placed as PlacedOn from Orders");

        // Act
        var columnNames = context.Schema.ViewColumnNames["OrderSummary"];

        // Assert
        Assert.Equal(new[] { "Amount", "PlacedOn" }, columnNames);
    }

    [Fact]
    public void IndexNames_ReturnsOnlyTheIndexesOfTheNamedTable()
    {
        // Arrange
        using var context = CreateContext();
        context.Operations.SetData("create table Customers (Id integer primary key, Name text, City text)");
        context.Operations.SetData("create table Suppliers (Id integer primary key, Name text)");
        context.Operations.SetData("create index IX_Customers_Name on Customers (Name)");
        context.Operations.SetData("create index IX_Customers_City on Customers (City)");
        context.Operations.SetData("create index IX_Suppliers_Name on Suppliers (Name)");

        // Act
        var indexNames = context.Schema.IndexNames["Customers"];

        // Assert
        Assert.Contains("IX_Customers_Name", indexNames);
        Assert.Contains("IX_Customers_City", indexNames);
        Assert.DoesNotContain("IX_Suppliers_Name", indexNames);
    }

    [Fact]
    public void IndexNames_ForATableWithoutIndexes_ReturnsEmpty()
    {
        // Arrange
        using var context = CreateContext();
        context.Operations.SetData("create table Plain (Id integer, Name text)");

        // Act
        var indexNames = context.Schema.IndexNames["Plain"];

        // Assert
        Assert.Empty(indexNames);
    }

    [Fact]
    public void IndexColumnNames_ReturnsTheIndexedColumnsInIndexOrder()
    {
        // Arrange - the index lists City before Name, which is the reverse of the table's own column
        // order, so a result in table order would not match.
        using var context = CreateContext();
        context.Operations.SetData("create table Contacts (Id integer primary key, Name text, City text)");
        context.Operations.SetData("create index IX_Contacts_CityName on Contacts (City, Name)");

        // Act
        var columnNames = context.Schema.IndexColumnNames["IX_Contacts_CityName"];

        // Assert
        Assert.Equal(new[] { "City", "Name" }, columnNames);
    }

    [Fact]
    public void IndexColumnNames_WithTheOwningTable_ReturnsTheSameColumns()
    {
        // Arrange
        using var context = CreateContext();
        context.Operations.SetData("create table Shipments (Id integer primary key, Carrier text)");
        context.Operations.SetData("create index IX_Shipments_Carrier on Shipments (Carrier)");

        // Act
        var columnNames = context.Schema.IndexColumnNames["Shipments", "IX_Shipments_Carrier"];

        // Assert
        Assert.Equal(new[] { "Carrier" }, columnNames);
    }

    [Fact]
    public void IndexColumnNames_WithAnUnrelatedTable_ReturnsEmpty()
    {
        // Arrange - the two-argument form exists to disambiguate, so it must not answer for an
        // index that belongs to a different table.
        using var context = CreateContext();
        context.Operations.SetData("create table Shipments (Id integer primary key, Carrier text)");
        context.Operations.SetData("create table Returns (Id integer primary key, Reason text)");
        context.Operations.SetData("create index IX_Shipments_Carrier on Shipments (Carrier)");

        // Act
        var columnNames = context.Schema.IndexColumnNames["Returns", "IX_Shipments_Carrier"];

        // Assert
        Assert.Empty(columnNames);
    }

    [Fact]
    public void IndexColumnNames_ForAnIndexThatDoesNotExist_ReturnsEmpty()
    {
        // Arrange
        using var context = CreateContext();
        context.Operations.SetData("create table Shipments (Id integer primary key, Carrier text)");

        // Act
        var columnNames = context.Schema.IndexColumnNames["IX_Nothing"];

        // Assert
        Assert.Empty(columnNames);
    }

    [Fact]
    public void ProcedureNames_OnAnEngineWithoutStoredProcedures_ReturnsEmpty()
    {
        // Arrange - SQLite has no stored procedures and its provider offers no Procedures
        // collection. That is an empty set, not a failure.
        using var context = CreateContext();
        context.Operations.SetData("create table Anything (Id integer primary key)");

        // Act
        var procedureNames = context.Schema.ProcedureNames;

        // Assert
        Assert.Empty(procedureNames);
    }

    [Fact]
    public void ParameterNamesAndTypes_OnAnEngineWithoutStoredProcedures_ReturnEmpty()
    {
        // Arrange
        using var context = CreateContext();
        context.Operations.SetData("create table Anything (Id integer primary key)");

        // Act
        var parameterNames = context.Schema.ParameterNames["spWhatever"];
        var parameterTypes = context.Schema.ParameterTypes["spWhatever"];

        // Assert
        Assert.Empty(parameterNames);
        Assert.Empty(parameterTypes);
    }

    [Fact]
    public void ViewNames_AfterTheLibraryCreatesATable_AreStillReadFromTheDatabase()
    {
        // Arrange - creating a table evicts every cached schema listing, views included. The
        // listing must be re-read rather than served from a cache the create invalidated.
        using var context = CreateContext();
        context.Operations.SetData("create table Base (Id integer primary key)");
        context.Operations.SetData("create view BaseView as select * from Base");
        Assert.Contains("BaseView", context.Schema.ViewNames);

        var added = new System.Data.DataTable("AddedLater");
        added.Columns.Add("Id", typeof(int));
        added.PrimaryKey = new[] { added.Columns["Id"]! };
        context.CreateDataTableIfNotExists(added);

        // Act
        var viewNames = context.Schema.ViewNames;

        // Assert
        Assert.Contains("BaseView", viewNames);
        Assert.Contains("AddedLater", context.Schema.TableNames);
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
