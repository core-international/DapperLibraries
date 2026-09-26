using System.Data;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Factory;
using DapperLibrary.Isam.DbContexts;
using Isam.Data.IsamClient;
using Xunit;

namespace DapperLibrary.Isam.Tests;

public class IsamProviderTests : IDisposable
{
    private readonly IsamSource _source = new();

    public void Dispose()
    {
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator = null;
        _source.Dispose();
    }

    [Fact]
    public void ProviderFactory_WrapsTheManagedIsamProvider()
    {
        var factory = new IsamProviderFactory();

        Assert.Same(IsamClientFactory.Instance, factory.ClientFactory);
        Assert.IsType<IsamConnection>(factory.CreateConnection());
        Assert.IsType<IsamDataAdapter>(factory.CreateDataAdapter());
        Assert.IsType<IsamDatabaseModel>(factory.DatabaseModel);
        Assert.Equal("Isam.Data.IsamClient", factory.ProviderTypeNamespace);
    }

    [Fact]
    public void ProviderFactory_ForwardsTheAdapterRowEvents()
    {
        var factory = new IsamProviderFactory();
        var events = new List<string>();
        factory.RowUpdating += (_, e) => events.Add("updating:" + e.StatementType);
        factory.RowUpdated += (_, e) => events.Add("updated:" + e.StatementType);

        using var connection = _source.OpenConnection();
        using (var create = connection.CreateCommand())
        {
            create.CommandText = "CREATE TABLE Items (Id LONG, Name TEXT(20))";
            create.ExecuteNonQuery();
        }

        var adapter = (IsamDataAdapter)factory.CreateDataAdapter();
        adapter.SelectCommand = new IsamCommand("SELECT Id, Name FROM Items", connection);
        using var builder = new IsamCommandBuilder(adapter);
        var table = new DataTable("Items");
        adapter.Fill(table);
        table.Rows.Add(1, "one");

        Assert.Equal(1, adapter.Update(table));
        Assert.Equal(new[] { "updating:Insert", "updated:Insert" }, events);
    }

    [Fact]
    public void DatabaseModel_DescribesTheJetDialect()
    {
        var model = new IsamDatabaseModel();

        Assert.Equal("[Order Lines]", model.EncloseInIdentifiers("Order Lines"));
        Assert.Equal("@", model.ParameterPrefix);
        Assert.Equal("255", model.Max);
        Assert.Null(model.IdentityInitializer);
        Assert.Equal("#2024-01-02 03:04:05#", model.FormatDatetimeAsString!(new DateTime(2024, 1, 2, 3, 4, 5)));
        Assert.IsType<IsamDatabaseModel>(model.Clone());
    }

    [Fact]
    public void EnumTypes_MapOntoIsamColumnTypes()
    {
        var types = new IsamDatabaseEnumTypes();

        Assert.Equal(IsamDbType.Boolean, types.Bool);
        Assert.Equal(IsamDbType.DateTime, types.DateTime);
        Assert.Equal(IsamDbType.Long, types.Int32);
        Assert.Equal(IsamDbType.BigInt, types.Int64);
        Assert.Equal(IsamDbType.Text, types.VarChar);
        Assert.Equal(IsamDbType.Memo, types.Text);
        Assert.Equal(IsamDbType.Guid, types.Guid);
    }

    [Fact]
    public void ModelTypes_AreNamesTheEngineAccepts()
    {
        using var context = _source.CreateContext();
        var types = context.DatabaseModel.Types;

        context.Operations.SetData(
            $"CREATE TABLE Mixed (Id {types.Int32}, Big {types.Int64}, Flag {types.Bool}, " +
            $"G {types.Guid}, D {types.Double}, S {types.Single}, B {types.Byte}, " +
            $"N {types.Decimal}, T {types.Text}, V {string.Format(types.VarChar, 40)}, " +
            $"C {string.Format(types.Char, 10)}, W {types.DateTime})");

        Assert.True(IsamSource.Lists(context.Schema.TableNames, "Mixed"));
    }

    [Fact]
    public void Use_WithConnectionString_MakesTheFactoryCreateIsamContexts()
    {
        using (var seed = _source.CreateContext())
        {
            seed.Operations.SetData("CREATE TABLE Registered (Id LONG)");
        }

        IsamDapperContext.Use(_source.ConnectionString, typeof(IsamConnection).Namespace!);
        using var context = DapperContextFactory.Instance.CreateDapperContext();

        Assert.IsType<IsamDapperContext>(context);
        Assert.IsType<IsamDatabaseModel>(context!.DatabaseModel);
        Assert.True(IsamSource.Lists(context.Schema.TableNames, "Registered"));
    }

    [Fact]
    public void UseOnce_RegistersACreatorThatProducesIsamContexts()
    {
        var creator = IsamDapperContext.UseOnce(_source.ConnectionString, typeof(IsamConnection).Namespace!);

        using var context = DapperContextFactory.Instance.CreateDapperContext();

        Assert.NotNull(creator);
        Assert.IsType<IsamDapperContext>(context);
        Assert.IsType<IsamDatabaseModel>(context!.DatabaseModel);
    }
}
