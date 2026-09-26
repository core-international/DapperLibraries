using System.Data;
using Access.Data.AccessClient;
using DapperLibrary.Access.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Factory;
using Xunit;

namespace DapperLibrary.Access.Tests;

public class AccessProviderTests : IDisposable
{
    private readonly AccessDatabaseFile _database = new();

    public void Dispose()
    {
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator = null;
        _database.Dispose();
    }

    [Fact]
    public void ProviderFactory_WrapsTheManagedAccessProvider()
    {
        var factory = new AccessProviderFactory();

        Assert.Same(AccessClientFactory.Instance, factory.ClientFactory);
        Assert.IsType<AccessConnection>(factory.CreateConnection());
        Assert.IsType<AccessDataAdapter>(factory.CreateDataAdapter());
        Assert.IsType<AccessDatabaseModel>(factory.DatabaseModel);
        Assert.Equal("Access.Data.AccessClient", factory.ProviderTypeNamespace);
    }

    [Fact]
    public void ProviderFactory_ForwardsTheAdapterRowEvents()
    {
        var factory = new AccessProviderFactory();
        var events = new List<string>();
        factory.RowUpdating += (_, e) => events.Add("updating:" + e.StatementType);
        factory.RowUpdated += (_, e) => events.Add("updated:" + e.StatementType);
        _database.Execute("CREATE TABLE Items (Id INTEGER PRIMARY KEY, Name VARCHAR(20))");

        using var connection = _database.OpenConnection();
        var adapter = (AccessDataAdapter)factory.CreateDataAdapter();
        adapter.SelectCommand = new AccessCommand("SELECT Id, Name FROM Items", connection);
        using var builder = new AccessCommandBuilder(adapter);
        var table = new DataTable("Items");
        adapter.Fill(table);
        table.Rows.Add(1, "one");

        Assert.Equal(1, adapter.Update(table));
        Assert.Equal(new[] { "updating:Insert", "updated:Insert" }, events);
    }

    [Fact]
    public void DatabaseModel_DescribesTheAccessDialect()
    {
        var model = new AccessDatabaseModel();

        Assert.Equal("[Order Lines]", model.EncloseInIdentifiers("Order Lines"));
        Assert.Equal("@", model.ParameterPrefix);
        Assert.Equal("255", model.Max);
        Assert.Null(model.IdentityInitializer);
        Assert.Equal("#2024-01-02 03:04:05#", model.FormatDatetimeAsString!(new DateTime(2024, 1, 2, 3, 4, 5)));
        Assert.IsType<AccessDatabaseModel>(model.Clone());
    }

    [Fact]
    public void EnumTypes_MapOntoAccessColumnTypes()
    {
        var types = new AccessDatabaseEnumTypes();

        Assert.Equal(AccessDbType.Boolean, types.Bool);
        Assert.Equal(AccessDbType.DateTime, types.DateTime);
        Assert.Equal(AccessDbType.Long, types.Int32);
        Assert.Equal(AccessDbType.BigInt, types.Int64);
        Assert.Equal(AccessDbType.Text, types.VarChar);
        Assert.Equal(AccessDbType.Guid, types.Guid);
    }

    [Fact]
    public void Use_WithConnectionString_MakesTheFactoryCreateAccessContexts()
    {
        _database.Execute("CREATE TABLE Registered (Id INTEGER PRIMARY KEY)");

        AccessDapperContext.Use(_database.ConnectionString, typeof(AccessConnection).Namespace!);
        using var context = DapperContextFactory.Instance.CreateDapperContext();

        Assert.IsType<AccessDapperContext>(context);
        Assert.Contains("Registered", context.Schema.TableNames);
    }
}
