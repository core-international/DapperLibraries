using DapperLibrary.Excel.DbContexts;
using DapperLibrary.Factory;
using DapperLibrary.Isam.DbContexts;
using Isam.Data.IsamClient;
using Xunit;

namespace DapperLibrary.Excel.Tests;

/// <summary>
/// The workbook context writing its own connection string: a consumer names a file, not an ISAM name.
/// </summary>
public class ExcelWorkbookContextTests : IDisposable
{
    private readonly WorkbookFile _workbook = new();

    public void Dispose()
    {
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator = null;
        _workbook.Dispose();
    }

    private static void Roundtrip(ExcelDapperContext context)
    {
        context.Operations.SetData("CREATE TABLE Customers (CustNo LONG, Name TEXT(30))");
        context.Operations.SetData("INSERT INTO Customers (CustNo, Name) VALUES ({0}, {1})", 1, "Acme");

        Assert.Equal("Acme", context.Operations.GetScalar<string>("SELECT Name FROM Customers WHERE CustNo = {0}", 1));
    }

    [Fact]
    public void ItIsAnIsamContext_SoTheFamilysDialectAndHelpersApply()
    {
        using var context = ExcelDapperContext.ForWorkbook(Path.Combine(_workbook.Path, "book.xlsx"));

        Assert.IsAssignableFrom<IsamDapperContext>(context);
        Assert.IsType<ExcelDatabaseModel>(context.DatabaseModel);
    }

    [Theory]
    [InlineData("book.xlsx", ExcelDapperContext.Excel12Xml)]
    [InlineData("book.xls", ExcelDapperContext.Excel8)]
    public void ForWorkbook_InfersTheIsamNameFromTheExtension(string fileName, string expected)
    {
        var file = Path.Combine(_workbook.Path, fileName);

        var extended = ExtendedPropertiesOf(ExcelDapperContext.ConnectionStringFor(file));

        Assert.Equal(expected + ";HDR=YES;", extended);
    }

    [Theory]
    [InlineData("book.xlsx")]
    [InlineData("book.xls")]
    public void ForWorkbook_ReadsAndWritesTheWorkbook(string fileName)
    {
        var file = Path.Combine(_workbook.Path, fileName);

        using var context = ExcelDapperContext.ForWorkbook(file);
        Roundtrip(context);

        Assert.True(File.Exists(file));
    }

    [Fact]
    public void ForWorkbook_TakesTheIsamNameItIsGiven()
    {
        // An .xls asked for explicitly, whatever the file is called.
        var extended = ExtendedPropertiesOf(
            ExcelConnectionStringFor("sheet.dat", ExcelDapperContext.Excel8));

        Assert.Equal(ExcelDapperContext.Excel8 + ";HDR=YES;", extended);
    }

    [Fact]
    public void HeaderRow_IsWrittenAsHdr()
    {
        Assert.Equal(ExcelDapperContext.Excel12Xml + ";HDR=NO;",
            ExtendedPropertiesOf(ExcelConnectionStringFor("book.xlsx", headerRow: false)));
    }

    [Fact]
    public void ForDirectory_TreatsTheDirectoryAsTheSource()
    {
        using var context = ExcelDapperContext.ForDirectory(_workbook.Path);

        Roundtrip(context);
    }

    [Fact]
    public void UseWorkbook_MakesTheFactoryCreateExcelContexts()
    {
        ExcelDapperContext.UseWorkbook(Path.Combine(_workbook.Path, "book.xlsx"));

        using var context = DapperContextFactory.Instance.CreateDapperContext();

        Assert.IsType<ExcelDapperContext>(context);
    }

    private string ExcelConnectionStringFor(string fileName, string? isamName = null, bool headerRow = true) =>
        ExcelDapperContext.ConnectionStringFor(Path.Combine(_workbook.Path, fileName), isamName, headerRow);

    private static string ExtendedPropertiesOf(string connectionString) =>
        new IsamConnectionStringBuilder(connectionString).ExtendedProperties;
}
