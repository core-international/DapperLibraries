using System.Data;
using DapperLibrary.Isam.DbContexts;
using Xunit;

namespace DapperLibrary.Isam.Tests;

/// <summary>
/// End-to-end coverage of <see cref="IsamDapperContext" /> against real files written by the managed provider:
/// every assertion reads back what the format actually stored.
/// </summary>
/// <remarks>
/// The life-cycle theories run one <see cref="DapperContext" /> pipeline over every format this package serves,
/// which is what pins "one dialect, six formats". They mirror the provider's own TestTableLifeCycleTests, so a
/// format regression shows up here as well as there.
/// </remarks>
public class IsamDapperContextTests
{
    public class Customer
    {
        public int CustNo { get; set; }
        public string? Name { get; set; }
        public decimal? Credit { get; set; }
    }

    /// <summary>Every directory-shaped format, written as a consumer writes it.</summary>
    public static TheoryData<string> DirectoryFormats => new()
    {
        IsamSource.DBase,
        IsamSource.FoxPro,
        IsamSource.Text,
        IsamSource.Lotus,
    };

    private static void SeedCustomers(IsamDapperContext context)
    {
        context.Operations.SetData(
            "CREATE TABLE Customers (CustNo LONG, Name TEXT(30), Credit CURRENCY)");
        context.Operations.SetData("INSERT INTO Customers (CustNo, Name, Credit) VALUES ({0}, {1}, {2})", 1, "Acme", 100m);
        context.Operations.SetData("INSERT INTO Customers (CustNo, Name, Credit) VALUES ({0}, {1}, {2})", 2, "Bravo", 250m);
    }

    [Theory]
    [MemberData(nameof(DirectoryFormats))]
    public void ATableIsCreatedFilledQueriedAndDroppedInADirectory(string format)
    {
        using var source = new IsamSource(format);
        using var context = source.CreateContext();

        SeedCustomers(context);

        var rows = context.Operations.GetDataTable("SELECT CustNo, Name FROM Customers ORDER BY CustNo")!;
        Assert.Equal(2, rows.Rows.Count);
        Assert.Equal("Acme", rows.Rows[0]["Name"]);

        context.Operations.SetData("DROP TABLE Customers");
        Assert.False(IsamSource.Lists(context.Schema.TableNames, "Customers"));
    }

    [Fact]
    public void ATableIsCreatedFilledQueriedAndDroppedInAnHtmlDocument()
    {
        using var source = IsamSource.HtmlDocument();
        using var context = source.CreateContext();

        SeedCustomers(context);

        Assert.Equal("Bravo", context.Operations.GetScalar<string>("SELECT Name FROM Customers WHERE CustNo = {0}", 2));

        context.Operations.SetData("DROP TABLE Customers");
        Assert.False(IsamSource.Lists(context.Schema.TableNames, "Customers"));
    }

    [Theory]
    [MemberData(nameof(DirectoryFormats))]
    public void Query_MapsRowsOntoObjects(string format)
    {
        using var source = new IsamSource(format);
        using var context = source.CreateContext();
        SeedCustomers(context);

        var customers = context.Operations.Query<Customer>(
            "SELECT CustNo, Name, Credit FROM Customers WHERE Credit > {0} ORDER BY CustNo", 50m)!.ToList();

        Assert.Equal(2, customers.Count);
        Assert.Equal("Acme", customers[0].Name);
        Assert.Equal(250m, customers[1].Credit);
    }

    [Fact]
    public void GetScalar_ReturnsTheAggregate()
    {
        using var source = new IsamSource();
        using var context = source.CreateContext();
        SeedCustomers(context);

        Assert.Equal(350m, context.Operations.GetScalar<decimal>("SELECT SUM(Credit) FROM Customers"));
    }

    [Fact]
    public void SetData_WithPlaceholders_WritesTheRowsToTheTableFile()
    {
        using var source = new IsamSource();
        using (var context = source.CreateContext())
        {
            SeedCustomers(context);
        }

        Assert.True(File.Exists(Path.Combine(source.Path, "Customers.dbf"))
                    || File.Exists(Path.Combine(source.Path, "CUSTOMERS.DBF")));
        Assert.Equal("Bravo", source.Scalar("SELECT Name FROM Customers WHERE CustNo = 2"));
    }

    /// <remarks>
    /// Inserts only. An ISAM table has no primary key for a SELECT to report, so the ADO.NET command builder
    /// cannot generate an UPDATE or a DELETE for one ("Dynamic SQL generation for the UpdateCommand is not
    /// supported against a SelectCommand that does not return any key column information"): change existing rows
    /// with an UPDATE statement of your own instead.
    /// </remarks>
    [Fact]
    public void SaveDataTable_WritesTheAddedRowsAndReportsEachOne()
    {
        using var source = new IsamSource();
        using var context = source.CreateContext();
        SeedCustomers(context);
        var table = context.Operations.GetDataTable("SELECT CustNo, Name, Credit FROM Customers ORDER BY CustNo")!;
        table.TableName = "Customers";
        table.Rows.Add(3, "Charlie", 75m);

        var updatedRows = new List<StatementType>();
        var saved = context.Operations.SaveDataTable(table, rowUpdatedHandler: (_, e) => updatedRows.Add(e.StatementType));

        Assert.Equal(1, saved);
        Assert.Equal(new[] { StatementType.Insert }, updatedRows);
        Assert.Equal("Charlie", context.Operations.GetScalar<string>("SELECT Name FROM Customers WHERE CustNo = {0}", 3));
    }

    [Fact]
    public void SaveDataTable_CannotGenerateAnUpdateForAKeylessIsamTable()
    {
        using var source = new IsamSource();
        using var context = source.CreateContext();
        SeedCustomers(context);
        var table = context.Operations.GetDataTable("SELECT CustNo, Name, Credit FROM Customers ORDER BY CustNo")!;
        table.TableName = "Customers";
        table.Rows[0]["Name"] = "Acme Renamed";

        // Setting PrimaryKey on the DataTable does not help: the builder asks the SelectCommand's schema.
        table.PrimaryKey = new[] { table.Columns["CustNo"]! };

        Assert.ThrowsAny<Exception>(() => context.Operations.SaveDataTable(table));
    }

    [Fact]
    public void Schema_ReportsTheTablesAndTheirColumns()
    {
        using var source = new IsamSource();
        using var context = source.CreateContext();
        SeedCustomers(context);

        var listed = IsamSource.Listed(context.Schema.TableNames, "Customers");

        Assert.Equal(new[] { "CustNo", "Name", "Credit" }, context.Schema.ColumnNames[listed],
            StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public void FormatDatetimeAsString_ProducesALiteralTheEngineAccepts()
    {
        using var source = new IsamSource(IsamSource.Text);
        using var context = source.CreateContext();
        context.Operations.SetData("CREATE TABLE Events (Id LONG, At DATETIME)");
        var at = new DateTime(2024, 5, 6, 7, 8, 9);

        var literal = context.DatabaseModel.FormatDatetimeAsString!(at);
        context.Operations.SetData($"INSERT INTO Events (Id, At) VALUES (1, {literal})");

        Assert.Equal(at, context.Operations.GetScalar<DateTime>("SELECT At FROM Events WHERE Id = {0}", 1));
    }

    /// <summary>
    /// A dBASE <c>D</c> field holds eight digits of <c>YYYYMMDD</c> and no time, so the date survives and the
    /// time of day does not. Only FoxPro has a column that keeps both.
    /// </summary>
    [Fact]
    public void FormatDatetimeAsString_OnDBase_KeepsTheDateAndDropsTheTime()
    {
        using var source = new IsamSource(IsamSource.DBase);
        using var context = source.CreateContext();
        context.Operations.SetData("CREATE TABLE Events (Id LONG, At DATETIME)");
        var at = new DateTime(2024, 5, 6, 7, 8, 9);

        var literal = context.DatabaseModel.FormatDatetimeAsString!(at);
        context.Operations.SetData($"INSERT INTO Events (Id, At) VALUES (1, {literal})");

        Assert.Equal(at.Date, context.Operations.GetScalar<DateTime>("SELECT At FROM Events WHERE Id = {0}", 1));
    }

    /// <remarks>
    /// The values come back, but not always in the CLR type they went in as: dBASE has one numeric field type,
    /// so a DOUBLE column is an <c>N(20,8)</c> field and reads back as a decimal. Convert rather than cast.
    /// </remarks>
    [Fact]
    public void ModelTypes_CreateColumnsThatRoundTripTheirClrValues()
    {
        using var source = new IsamSource();
        using var context = source.CreateContext();
        var types = context.DatabaseModel.Types;
        context.Operations.SetData(
            $"CREATE TABLE Mixed (Id {types.Int32}, Big {types.Int64}, Flag {types.Bool}, " +
            $"G {types.Guid}, D {types.Double}, T {types.Text}, V {string.Format(types.VarChar, 40)})");
        var guid = Guid.NewGuid();

        context.Operations.SetData("INSERT INTO Mixed (Id, Big, Flag, G, D, T, V) VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6})",
            1, 9007199254740993L, true, guid.ToString(), 1.5d, "long text", "short");
        var row = context.Operations.GetDataTable("SELECT * FROM Mixed")!.Rows[0];

        Assert.Equal(9007199254740993L, Convert.ToInt64(row["Big"]));
        Assert.Equal(true, row["Flag"]);
        Assert.Equal(guid, Guid.Parse(row["G"]!.ToString()!));
        Assert.Equal(1.5d, Convert.ToDouble(row["D"]));
        Assert.Equal("long text", row["T"]);
        Assert.Equal("short", row["V"]);
    }

    [Fact]
    public void RollbackTransaction_UndoesTheWritesMadeInsideIt()
    {
        using var source = new IsamSource();
        using var context = source.CreateContext();
        SeedCustomers(context);

        context.BeginTransaction();
        context.Operations.SetData("DELETE FROM Customers WHERE CustNo = {0}", 1);
        context.RollbackTransaction();

        Assert.Equal("Acme", context.Operations.GetScalar<string>("SELECT Name FROM Customers WHERE CustNo = {0}", 1));
    }

    [Fact]
    public void CommitTransaction_KeepsTheWritesMadeInsideIt()
    {
        using var source = new IsamSource();
        using var context = source.CreateContext();
        SeedCustomers(context);

        context.BeginTransaction();
        context.Operations.SetData("DELETE FROM Customers WHERE CustNo = {0}", 1);
        context.CommitTransaction();

        Assert.Null(context.Operations.GetScalar<string>("SELECT Name FROM Customers WHERE CustNo = {0}", 1));
    }
}
