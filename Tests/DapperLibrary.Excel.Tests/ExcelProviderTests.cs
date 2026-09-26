using DapperLibrary.DbContexts.Model;
using DapperLibrary.Excel.DbContexts;
using DapperLibrary.Factory;
using DapperLibrary.Isam;
using DapperLibrary.Isam.DbContexts;
using Isam.Data.IsamClient;
using Xunit;

namespace DapperLibrary.Excel.Tests;

public class ExcelProviderTests : IDisposable
{
    private readonly WorkbookFile _workbook = new();

    public void Dispose()
    {
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator = null;
        _workbook.Dispose();
    }

    [Fact]
    public void ProviderFactory_IsTheIsamProviderWithTheWorkbookDialect()
    {
        var factory = new ExcelProviderFactory();

        Assert.IsAssignableFrom<IsamProviderFactory>(factory);
        Assert.Same(IsamClientFactory.Instance, factory.ClientFactory);
        Assert.IsType<IsamConnection>(factory.CreateConnection());
        Assert.IsType<IsamDataAdapter>(factory.CreateDataAdapter());
        Assert.IsType<ExcelDatabaseModel>(factory.DatabaseModel);
        Assert.Equal("Isam.Data.IsamClient", factory.ProviderTypeNamespace);
    }

    [Fact]
    public void DatabaseModel_KeepsTheJetDialectAndClonesAsItself()
    {
        var model = new ExcelDatabaseModel();

        Assert.Equal("[Order Lines]", model.EncloseInIdentifiers("Order Lines"));
        Assert.Equal("@", model.ParameterPrefix);
        Assert.Equal("255", model.Max);
        Assert.Null(model.IdentityInitializer);
        Assert.Equal("#2024-01-02 03:04:05#", model.FormatDatetimeAsString!(new DateTime(2024, 1, 2, 3, 4, 5)));

        // The clone must not fall back to the base dialect.
        Assert.IsType<ExcelDatabaseModel>(model.Clone());
    }

    [Fact]
    public void ModelTypes_NarrowTheIsamMapToWhatACellHolds()
    {
        var types = new ExcelDatabaseModelTypes();

        Assert.Equal("DECIMAL(19,0)", types.Int64);
        Assert.Equal("INTEGER", types.Int16);
        Assert.Equal("INTEGER", types.Byte);
        Assert.Equal("DOUBLE", types.Single);
        Assert.Equal("CHAR(36)", types.Guid);

        // Everything else stays the shared Jet map.
        Assert.Equal(new IsamDatabaseModelTypes().Int32, types.Int32);
        Assert.Equal(new IsamDatabaseModelTypes().DateTime, types.DateTime);
    }

    [Fact]
    public void EnumTypes_AreTheIsamOnes()
    {
        var types = new ExcelDatabaseModel().EnumTypes;

        Assert.Equal(IsamDbType.Boolean, types.Bool);
        Assert.Equal(IsamDbType.DateTime, types.DateTime);
        Assert.Equal(IsamDbType.Long, types.Int32);
    }

    [Fact]
    public void Use_WithConnectionString_MakesTheFactoryCreateExcelContexts()
    {
        using (var seed = _workbook.CreateContext())
        {
            seed.Operations.SetData("CREATE TABLE Registered (Id LONG)");
        }

        ExcelDapperContext.Use(_workbook.ConnectionString, typeof(IsamConnection).Namespace!);
        using var context = DapperContextFactory.Instance.CreateDapperContext();

        Assert.IsType<ExcelDapperContext>(context);
        Assert.IsType<ExcelDatabaseModel>(context!.DatabaseModel);
        Assert.Contains(context.Schema.TableNames, n => WorkbookFile.BareName(n) == "Registered");
    }

    [Fact]
    public void ToExcelDapperContext_WorksThroughTheCallersConnection()
    {
        using var connection = _workbook.OpenConnection();
        using (var command = connection.CreateCommand())
        {
            command.CommandText = "CREATE TABLE Notes (Id LONG, Memo TEXT(40))";
            command.ExecuteNonQuery();
            command.CommandText = "INSERT INTO Notes (Id, Memo) VALUES (1, 'from the caller')";
            command.ExecuteNonQuery();
        }

        using var context = connection.ToExcelDapperContext();
        var notes = context.Operations.GetDataTable("SELECT * FROM Notes")!;

        Assert.Same(connection, context.CreateConnection());
        Assert.Single(notes.Rows);
        Assert.Equal("from the caller", notes.Rows[0]["Memo"]);
    }
}
