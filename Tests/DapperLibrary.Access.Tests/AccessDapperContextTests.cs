using System.Data;
using DapperLibrary.Access.DbContexts;
using DapperLibrary.DbContexts.Model;
using Xunit;

namespace DapperLibrary.Access.Tests;

/// <summary>
/// End-to-end coverage of <see cref="AccessDapperContext" /> against a real .accdb written by the
/// managed provider: every assertion reads back what the file actually stores.
/// </summary>
public class AccessDapperContextTests : IDisposable
{
    private readonly AccessDatabaseFile _database = new();

    public void Dispose() => _database.Dispose();

    public class Customer
    {
        public int CustNo { get; set; }
        public string? Name { get; set; }
        public decimal? Credit { get; set; }
    }

    private AccessDapperContext CreateContextWithCustomers()
    {
        var context = _database.CreateContext();
        context.Operations.SetData(
            "CREATE TABLE [Customers] ([CustNo] INTEGER, [Name] VARCHAR(30), [Credit] CURRENCY, PRIMARY KEY ([CustNo]))");
        context.Operations.SetData("INSERT INTO Customers (CustNo, Name, Credit) VALUES ({0}, {1}, {2})", 1, "Acme", 100m);
        context.Operations.SetData("INSERT INTO Customers (CustNo, Name, Credit) VALUES ({0}, {1}, {2})", 2, "Bravo", 250m);
        return context;
    }

    [Fact]
    public void SetData_WithPlaceholders_WritesTheRowsToTheFile()
    {
        using var context = CreateContextWithCustomers();

        Assert.Equal("Bravo", _database.Scalar("SELECT Name FROM Customers WHERE CustNo = 2"));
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
        Assert.Equal("Acme Renamed", _database.Scalar("SELECT Name FROM Customers WHERE CustNo = 1"));
        Assert.Equal("Charlie", _database.Scalar("SELECT Name FROM Customers WHERE CustNo = 3"));
    }

    [Fact]
    public void RollbackTransaction_UndoesTheWritesMadeInsideIt()
    {
        using var context = CreateContextWithCustomers();

        context.BeginTransaction();
        context.Operations.SetData("DELETE FROM Customers WHERE CustNo = {0}", 1);
        context.RollbackTransaction();

        Assert.Equal("Acme", _database.Scalar("SELECT Name FROM Customers WHERE CustNo = 1"));
    }

    [Fact]
    public void CommitTransaction_KeepsTheWritesMadeInsideIt()
    {
        using var context = CreateContextWithCustomers();

        context.BeginTransaction();
        context.Operations.SetData("DELETE FROM Customers WHERE CustNo = {0}", 1);
        context.CommitTransaction();

        Assert.Null(_database.Scalar("SELECT Name FROM Customers WHERE CustNo = 1"));
    }

    [Fact]
    public void Schema_ReportsTheTablesAndTheirColumns()
    {
        using var context = CreateContextWithCustomers();

        Assert.Contains("Customers", context.Schema.TableNames);
        Assert.Equal(new[] { "CustNo", "Name", "Credit" }, context.Schema.ColumnNames["Customers"]);
        Assert.Equal(new[] { "CustNo" }, context.Schema.PrimaryKeyColumnNames["Customers"]);
    }

    [Fact]
    public void Schema_FindsTheAutoNumberColumn()
    {
        using var context = _database.CreateContext();
        context.Operations.SetData("CREATE TABLE Tickets (Id COUNTER PRIMARY KEY, Title VARCHAR(20))");

        Assert.Equal("Id", context.Schema.IdentityColumn["Tickets"]);
    }

    [Fact]
    public void FormatDatetimeAsString_ProducesALiteralAccessAccepts()
    {
        using var context = _database.CreateContext();
        context.Operations.SetData("CREATE TABLE Events (Id INTEGER PRIMARY KEY, At DATETIME)");
        var at = new DateTime(2024, 5, 6, 7, 8, 9);

        var literal = context.DatabaseModel.FormatDatetimeAsString!(at);
        context.Operations.SetData($"INSERT INTO Events (Id, At) VALUES (1, {literal})");

        Assert.Equal(at, _database.Scalar("SELECT At FROM Events WHERE Id = 1"));
    }

    [Fact]
    public void ModelTypes_CreateColumnsThatRoundTripTheirClrValues()
    {
        using var context = _database.CreateContext();
        var types = context.DatabaseModel.Types;
        var column = context.DatabaseModel.EncloseInIdentifiers("Big");
        context.Operations.SetData(
            $"CREATE TABLE Mixed (Id {types.Int32}, {column} {types.Int64}, Flag {types.Bool}, G {types.Guid}, " +
            $"D {types.Double}, T {types.Text}, V {string.Format(types.VarChar, 40)}, " +
            $"Bin {string.Format(types.VarBinary, 16)}, Fx {string.Format(types.Binary, 4)}, U {types.UInt64}, PRIMARY KEY (Id))");
        var guid = Guid.NewGuid();
        var bytes = new byte[] { 1, 2, 3 };

        context.Operations.SetData(
            "INSERT INTO Mixed (Id, [Big], Flag, G, D, T, V, Bin, Fx, U) VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9})",
            1, 9007199254740993L, true, guid, 1.5d, new string('x', 1000), "short", bytes, bytes, 18446744073709551615m);
        var row = context.Operations.GetDataTable("SELECT * FROM Mixed")!.Rows[0];

        Assert.Equal(9007199254740993L, row["Big"]);
        Assert.Equal(true, row["Flag"]);
        Assert.Equal(guid, row["G"]);
        Assert.Equal(1.5d, row["D"]);
        Assert.Equal(new string('x', 1000), row["T"]);
        Assert.Equal("short", row["V"]);
        Assert.Equal(bytes, (byte[])row["Bin"]);
        Assert.Equal(new byte[] { 1, 2, 3, 0 }, (byte[])row["Fx"]);
        Assert.Equal(18446744073709551615m, row["U"]);
    }
}
