using System.Data;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Paradox.DbContexts;
using Xunit;

namespace DapperLibrary.Paradox.Tests;

/// <summary>
/// End-to-end coverage of <see cref="ParadoxDapperContext" /> against real .DB files written by the
/// managed provider: every assertion reads back what Paradox actually stored.
/// </summary>
public class ParadoxDapperContextTests : IDisposable
{
    private readonly ParadoxDirectory _directory = new();

    public void Dispose() => _directory.Dispose();

    public class Customer
    {
        public int CustNo { get; set; }
        public string? Name { get; set; }
        public decimal? Credit { get; set; }
    }

    private ParadoxDapperContext CreateContextWithCustomers()
    {
        var context = _directory.CreateContext();
        context.Operations.SetData(
            "CREATE TABLE \"Customers\" (\"CustNo\" INTEGER, \"Name\" VARCHAR(30), \"Credit\" MONEY, PRIMARY KEY (\"CustNo\"))");
        context.Operations.SetData("INSERT INTO Customers (CustNo, Name, Credit) VALUES ({0}, {1}, {2})", 1, "Acme", 100m);
        context.Operations.SetData("INSERT INTO Customers (CustNo, Name, Credit) VALUES ({0}, {1}, {2})", 2, "Bravo", 250m);
        return context;
    }

    [Fact]
    public void SetData_WithPlaceholders_WritesTheRowsToTheTableFile()
    {
        using var context = CreateContextWithCustomers();

        Assert.True(File.Exists(System.IO.Path.Combine(_directory.Path, "Customers.DB"))
                    || File.Exists(System.IO.Path.Combine(_directory.Path, "CUSTOMERS.DB")));
        Assert.Equal("Bravo", _directory.Scalar("SELECT Name FROM Customers WHERE CustNo = 2"));
    }

    [Fact]
    public void GetDataTable_ReturnsTheStoredRows()
    {
        using var context = CreateContextWithCustomers();

        var table = context.Operations.GetDataTable("SELECT CustNo, Name FROM Customers ORDER BY CustNo")!;

        Assert.Equal(2, table.Rows.Count);
        Assert.Equal("Acme", table.Rows[0]["Name"]);
        Assert.Equal(2, table.Rows[1]["CustNo"]);
    }

    [Fact]
    public void Query_MapsRowsOntoObjects()
    {
        using var context = CreateContextWithCustomers();

        var customers = context.Operations.Query<Customer>(
            "SELECT CustNo, Name, Credit FROM Customers WHERE Credit > {0} ORDER BY CustNo", 50m)!.ToList();

        Assert.Equal(2, customers.Count);
        Assert.Equal("Acme", customers[0].Name);
        Assert.Equal(250m, customers[1].Credit);
    }

    [Fact]
    public void GetScalar_ReturnsTheAggregate()
    {
        using var context = CreateContextWithCustomers();

        var total = context.Operations.GetScalar<decimal>("SELECT SUM(Credit) FROM Customers");

        Assert.Equal(350m, total);
    }

    [Fact]
    public void SaveDataTable_WritesUpdatesAndInsertsAndReportsEachRow()
    {
        using var context = CreateContextWithCustomers();
        var table = context.Operations.GetDataTable("SELECT CustNo, Name, Credit FROM Customers ORDER BY CustNo")!;
        table.TableName = "Customers";
        table.PrimaryKey = new[] { table.Columns["CustNo"]! };
        table.Rows[0]["Name"] = "Acme Renamed";
        table.Rows.Add(3, "Charlie", 75m);

        var updatedRows = new List<StatementType>();
        var saved = context.Operations.SaveDataTable(table, rowUpdatedHandler: (_, e) => updatedRows.Add(e.StatementType));

        Assert.Equal(2, saved);
        Assert.Contains(StatementType.Update, updatedRows);
        Assert.Contains(StatementType.Insert, updatedRows);
        Assert.Equal("Acme Renamed", _directory.Scalar("SELECT Name FROM Customers WHERE CustNo = 1"));
        Assert.Equal("Charlie", _directory.Scalar("SELECT Name FROM Customers WHERE CustNo = 3"));
    }

    [Fact]
    public void RollbackTransaction_UndoesTheWritesMadeInsideIt()
    {
        using var context = CreateContextWithCustomers();

        context.BeginTransaction();
        context.Operations.SetData("DELETE FROM Customers WHERE CustNo = {0}", 1);
        context.RollbackTransaction();

        Assert.Equal("Acme", _directory.Scalar("SELECT Name FROM Customers WHERE CustNo = 1"));
    }

    [Fact]
    public void CommitTransaction_KeepsTheWritesMadeInsideIt()
    {
        using var context = CreateContextWithCustomers();

        context.BeginTransaction();
        context.Operations.SetData("DELETE FROM Customers WHERE CustNo = {0}", 1);
        context.CommitTransaction();

        Assert.Null(_directory.Scalar("SELECT Name FROM Customers WHERE CustNo = 1"));
    }

    [Fact]
    public void Schema_ReportsTheTablesAndTheirColumns()
    {
        using var context = CreateContextWithCustomers();

        Assert.Contains(context.Schema.TableNames, n => string.Equals(n, "Customers", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(new[] { "CustNo", "Name", "Credit" }, context.Schema.ColumnNames["Customers"]);
        Assert.Equal(new[] { "CustNo" }, context.Schema.PrimaryKeyColumnNames["Customers"]);
    }

    [Fact]
    public void FormatDatetimeAsString_ProducesALiteralParadoxAccepts()
    {
        using var context = _directory.CreateContext();
        context.Operations.SetData("CREATE TABLE Events (Id INTEGER, At TIMESTAMP, PRIMARY KEY (Id))");
        var at = new DateTime(2024, 5, 6, 7, 8, 9);

        var literal = context.DatabaseModel.FormatDatetimeAsString!(at);
        context.Operations.SetData($"INSERT INTO Events (Id, At) VALUES (1, {literal})");

        Assert.Equal(at, _directory.Scalar("SELECT At FROM Events WHERE Id = 1"));
    }

    [Fact]
    public void ModelTypes_CreateColumnsThatRoundTripTheirClrValues()
    {
        using var context = _directory.CreateContext();
        var types = context.DatabaseModel.Types;
        var column = context.DatabaseModel.EncloseInIdentifiers("Big");
        context.Operations.SetData(
            $"CREATE TABLE Mixed (Id {types.Int32}, {column} {types.Int64}, Flag {types.Bool}, " +
            $"G {types.Guid}, D {types.Double}, T {types.Text}, V {string.Format(types.VarChar, 40)}, PRIMARY KEY (Id))");
        var guid = Guid.NewGuid();

        context.Operations.SetData("INSERT INTO Mixed (Id, \"Big\", Flag, G, D, T, V) VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6})",
            1, 9007199254740993L, true, guid.ToString(), 1.5d, "long text", "short");
        var row = context.Operations.GetDataTable("SELECT * FROM Mixed")!.Rows[0];

        Assert.Equal(9007199254740993L, Convert.ToInt64(row["Big"]));
        Assert.Equal(true, row["Flag"]);
        Assert.Equal(guid.ToString(), row["G"]);
        Assert.Equal(1.5d, row["D"]);
        Assert.Equal("long text", row["T"]);
        Assert.Equal("short", row["V"]);
    }
}
