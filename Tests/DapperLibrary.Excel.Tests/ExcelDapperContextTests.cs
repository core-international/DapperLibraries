using DapperLibrary.Excel.DbContexts;
using Xunit;

namespace DapperLibrary.Excel.Tests;

/// <summary>
/// End-to-end coverage of <see cref="ExcelDapperContext" /> against real workbooks, over both file formats and
/// both shapes of Data Source - the DapperLibrary counterpart of the provider's own workbook life-cycle tests.
/// </summary>
public class ExcelDapperContextTests
{
    public class Customer
    {
        public int CustNo { get; set; }
        public string? Name { get; set; }
        public decimal? Credit { get; set; }
    }

    private static void SeedCustomers(ExcelDapperContext context)
    {
        context.Operations.SetData("CREATE TABLE Customers (CustNo LONG, Name TEXT(30), Credit CURRENCY)");
        context.Operations.SetData("INSERT INTO Customers (CustNo, Name, Credit) VALUES ({0}, {1}, {2})", 1, "Acme", 100m);
        context.Operations.SetData("INSERT INTO Customers (CustNo, Name, Credit) VALUES ({0}, {1}, {2})", 2, "Bravo", 250m);
    }

    [Theory]
    [InlineData(WorkbookFile.Xlsx)]
    [InlineData(WorkbookFile.Xls)]
    public void ATableIsCreatedFilledQueriedAndDroppedInAWorkbook(string isam)
    {
        using var workbook = new WorkbookFile(isam);
        using var context = workbook.CreateContext();

        SeedCustomers(context);

        var rows = context.Operations.GetDataTable("SELECT CustNo, Name FROM Customers ORDER BY CustNo")!;
        Assert.Equal(2, rows.Rows.Count);
        Assert.Equal("Acme", rows.Rows[0]["Name"]);
        Assert.True(File.Exists(workbook.File));

        context.Operations.SetData("DROP TABLE Customers");
        Assert.DoesNotContain(context.Schema.TableNames, n => WorkbookFile.BareName(n) == "Customers");
    }

    [Theory]
    [InlineData(WorkbookFile.Xlsx)]
    [InlineData(WorkbookFile.Xls)]
    public void ATableIsCreatedFilledQueriedAndDroppedInADirectoryOfWorkbooks(string isam)
    {
        using var workbook = new WorkbookFile(isam, directorySource: true);
        using var context = workbook.CreateContext();

        SeedCustomers(context);

        Assert.Equal(350m, context.Operations.GetScalar<decimal>("SELECT SUM(Credit) FROM Customers"));

        context.Operations.SetData("DROP TABLE Customers");
    }

    [Theory]
    [InlineData(WorkbookFile.Xlsx)]
    [InlineData(WorkbookFile.Xls)]
    public void Query_MapsRowsOntoObjects(string isam)
    {
        using var workbook = new WorkbookFile(isam);
        using var context = workbook.CreateContext();
        SeedCustomers(context);

        var customers = context.Operations.Query<Customer>(
            "SELECT CustNo, Name, Credit FROM Customers WHERE Credit > {0} ORDER BY CustNo", 50m)!.ToList();

        Assert.Equal(2, customers.Count);
        Assert.Equal("Acme", customers[0].Name);
        Assert.Equal(250m, customers[1].Credit);
    }

    [Fact]
    public void Schema_ReportsTheWorksheetAndItsColumns()
    {
        using var workbook = new WorkbookFile();
        using var context = workbook.CreateContext();
        SeedCustomers(context);

        var listed = context.Schema.TableNames.Single(n => WorkbookFile.BareName(n) == "Customers");

        Assert.Equal(new[] { "CustNo", "Name", "Credit" }, context.Schema.ColumnNames[listed]);
    }

    [Fact]
    public void FormatDatetimeAsString_ProducesALiteralTheEngineAccepts()
    {
        using var workbook = new WorkbookFile();
        using var context = workbook.CreateContext();
        context.Operations.SetData("CREATE TABLE Events (Id LONG, At DATETIME)");
        var at = new DateTime(2024, 5, 6, 7, 8, 9);

        var literal = context.DatabaseModel.FormatDatetimeAsString!(at);
        context.Operations.SetData($"INSERT INTO Events (Id, At) VALUES (1, {literal})");

        Assert.Equal(at, Convert.ToDateTime(workbook.Scalar("SELECT At FROM Events WHERE Id = 1")));
    }

    [Fact]
    public void ModelTypes_CreateColumnsThatRoundTripTheirClrValues()
    {
        using var workbook = new WorkbookFile();
        using var context = workbook.CreateContext();
        var types = context.DatabaseModel.Types;
        context.Operations.SetData(
            $"CREATE TABLE Mixed (Id {types.Int32}, Big {types.Int64}, Flag {types.Bool}, " +
            $"G {types.Guid}, D {types.Double}, S {types.Single}, B {types.Byte}, " +
            $"V {string.Format(types.VarChar, 40)})");
        var guid = Guid.NewGuid();

        context.Operations.SetData("INSERT INTO Mixed (Id, Big, Flag, G, D, S, B, V) VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7})",
            1, 123456789012345L, true, guid.ToString(), 1.5d, 2.5f, (byte)7, "short");
        var row = context.Operations.GetDataTable("SELECT * FROM Mixed")!.Rows[0];

        Assert.Equal(1, Convert.ToInt32(row["Id"]));
        Assert.Equal(123456789012345L, Convert.ToInt64(row["Big"]));
        Assert.Equal(true, row["Flag"]);
        Assert.Equal(guid, Guid.Parse(row["G"]!.ToString()!));
        Assert.Equal(1.5d, Convert.ToDouble(row["D"]));
        Assert.Equal(2.5d, Convert.ToDouble(row["S"]));
        Assert.Equal(7, Convert.ToInt32(row["B"]));
        Assert.Equal("short", row["V"]);
    }

    /// <summary>
    /// A workbook number carries fifteen significant digits, which is narrower than a double: a sixteenth digit
    /// is rounded away even though the value is well inside a double's exact integer range. No column type
    /// avoids it - the limit is the cell's.
    /// </summary>
    [Fact]
    public void AWorkbookNumber_KeepsFifteenSignificantDigits()
    {
        using var workbook = new WorkbookFile();
        using var context = workbook.CreateContext();
        var types = context.DatabaseModel.Types;
        context.Operations.SetData($"CREATE TABLE Wide (Id {types.Int32}, Big {types.Int64})");

        // 2^52: exact as a double, sixteen digits as text.
        context.Operations.SetData("INSERT INTO Wide (Id, Big) VALUES ({0}, {1})", 1, 4503599627370496L);

        // A DECIMAL column reads back as a decimal, so that is what to ask for.
        Assert.Equal(4503599627370500m, context.Operations.GetScalar<decimal>("SELECT Big FROM Wide WHERE Id = {0}", 1));
    }
}
