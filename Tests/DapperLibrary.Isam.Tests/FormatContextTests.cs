using DapperLibrary.Factory;
using DapperLibrary.Isam.DbContexts;
using DapperLibrary.Isam.DbContexts.DBase;
using DapperLibrary.Isam.DbContexts.FoxPro;
using DapperLibrary.Isam.DbContexts.Html;
using DapperLibrary.Isam.DbContexts.Lotus;
using DapperLibrary.Isam.DbContexts.Text;
using Isam.Data.IsamClient;
using Xunit;

namespace DapperLibrary.Isam.Tests;

/// <summary>
/// The per-format contexts: each one writes its own connection string, so a consumer names a directory or a file
/// instead of an ISAM name. One life cycle apiece proves the recipe is the right one.
/// </summary>
public class FormatContextTests : IDisposable
{
    private readonly TempDirectory _directory = new();

    public void Dispose()
    {
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator = null;
        _directory.Dispose();
    }

    private static void Roundtrip(IsamDapperContext context)
    {
        context.Operations.SetData("CREATE TABLE Customers (CustNo LONG, Name TEXT(30))");
        context.Operations.SetData("INSERT INTO Customers (CustNo, Name) VALUES ({0}, {1})", 1, "Acme");

        Assert.Equal("Acme", context.Operations.GetScalar<string>("SELECT Name FROM Customers WHERE CustNo = {0}", 1));
    }

    [Fact]
    public void DBase_ForDirectory_ReadsAndWritesDbfTables()
    {
        using var context = DBaseDapperContext.ForDirectory(_directory.Path);

        Roundtrip(context);

        Assert.Equal("dBASE IV;", ExtendedPropertiesOf(DBaseDapperContext.ConnectionStringFor(_directory.Path)));
        Assert.True(Directory.GetFiles(_directory.Path, "*.dbf").Length > 0);
    }

    [Fact]
    public void DBase_TakesTheVersionItIsGiven()
    {
        Assert.Equal("dBASE III;",
            ExtendedPropertiesOf(DBaseDapperContext.ConnectionStringFor(_directory.Path, DBaseDapperContext.DBaseIII)));
    }

    [Fact]
    public void FoxPro_ForDirectory_ReadsAndWritesDbfTables()
    {
        using var context = FoxProDapperContext.ForDirectory(_directory.Path);

        Roundtrip(context);

        Assert.Equal("FoxPro 2.6;", ExtendedPropertiesOf(FoxProDapperContext.ConnectionStringFor(_directory.Path)));
    }

    [Fact]
    public void FoxPro_BringsItsOwnDialect()
    {
        using var context = FoxProDapperContext.ForDirectory(_directory.Path);

        Assert.IsType<FoxProDatabaseModel>(context.DatabaseModel);
        Assert.Equal("DATETIME2", context.DatabaseModel.Types.DateTime);
        Assert.IsType<FoxProDatabaseModel>(context.DatabaseModel.Clone());
    }

    /// <summary>
    /// The point of the FoxPro dialect: its <c>T</c> field keeps the time of day, which the shared
    /// <c>DATETIME</c> - a date-only dBASE <c>D</c> field in either format - does not.
    /// </summary>
    [Fact]
    public void FoxPro_DateTimeColumn_KeepsTheTimeOfDay()
    {
        using var context = FoxProDapperContext.ForDirectory(_directory.Path, FoxProDapperContext.VisualFoxPro);
        var at = new DateTime(2024, 5, 6, 7, 8, 9);

        context.Operations.SetData($"CREATE TABLE Events (Id LONG, At {context.DatabaseModel.Types.DateTime})");
        context.Operations.SetData("INSERT INTO Events (Id, At) VALUES ({0}, {1})", 1, at);

        Assert.Equal(at, context.Operations.GetScalar<DateTime>("SELECT At FROM Events WHERE Id = {0}", 1));
    }

    [Fact]
    public void Text_ForDirectory_ReadsAndWritesDelimitedFiles()
    {
        using var context = TextDapperContext.ForDirectory(_directory.Path);

        Roundtrip(context);

        Assert.Equal("Text;", ExtendedPropertiesOf(TextDapperContext.ConnectionStringFor(_directory.Path)));
    }

    [Fact]
    public void Text_TakesTheFormatSettingsItIsGiven()
    {
        using var context = TextDapperContext.ForDirectory(_directory.Path, "FMT=TabDelimited");

        Roundtrip(context);

        Assert.Equal("Text;FMT=TabDelimited;",
            ExtendedPropertiesOf(TextDapperContext.ConnectionStringFor(_directory.Path, "FMT=TabDelimited")));
    }

    [Fact]
    public void Lotus_ForDirectory_ReadsAndWritesWorksheets()
    {
        using var context = LotusDapperContext.ForDirectory(_directory.Path);

        Roundtrip(context);

        Assert.Equal(IsamFormat.Lotus, FormatOf(LotusDapperContext.ConnectionStringFor(_directory.Path)));
    }

    [Fact]
    public void Lotus_ForWorksheet_ReadsAndWritesOneFile()
    {
        using var context = LotusDapperContext.ForWorksheet(Path.Combine(_directory.Path, "Customers.wk1"));

        Roundtrip(context);
    }

    [Fact]
    public void Html_ForDocument_ReadsAndWritesTheTablesOfAPage()
    {
        var page = _directory.Write("page.html", "<html><body></body></html>");
        using var context = HtmlDapperContext.ForDocument(page);

        Roundtrip(context);

        Assert.Equal(IsamFormat.Html, FormatOf(HtmlDapperContext.ConnectionStringFor(page)));
        Assert.Contains("Customers", File.ReadAllText(page), StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [MemberData(nameof(Registrations))]
    public void UseX_MakesTheFactoryCreateThatFormatsContext(Func<string, object> use, Type contextType, bool file)
    {
        var dataSource = file ? _directory.Write("page.html", "<html><body></body></html>") : _directory.Path;

        use(dataSource);
        using var context = DapperContextFactory.Instance.CreateDapperContext();

        Assert.IsType(contextType, context);
    }

    public static TheoryData<Func<string, object>, Type, bool> Registrations => new()
    {
        { p => DBaseDapperContext.UseDirectory(p), typeof(DBaseDapperContext), false },
        { p => FoxProDapperContext.UseDirectory(p), typeof(FoxProDapperContext), false },
        { p => TextDapperContext.UseDirectory(p), typeof(TextDapperContext), false },
        { p => LotusDapperContext.UseSource(p), typeof(LotusDapperContext), false },
        { p => HtmlDapperContext.UseDocument(p), typeof(HtmlDapperContext), true },
    };

    private static string ExtendedPropertiesOf(string connectionString) =>
        new IsamConnectionStringBuilder(connectionString).ExtendedProperties;

    private static IsamFormat FormatOf(string connectionString) =>
        new IsamConnectionStringBuilder(connectionString).Format;
}
