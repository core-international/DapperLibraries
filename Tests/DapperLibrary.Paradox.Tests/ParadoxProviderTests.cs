using System.Data;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Factory;
using DapperLibrary.Paradox.DbContexts;
using Paradox.Data.ParadoxClient;
using Xunit;

namespace DapperLibrary.Paradox.Tests;

public class ParadoxProviderTests : IDisposable
{
    private readonly ParadoxDirectory _directory = new();

    public void Dispose()
    {
        ((DapperContextFactoryInternal)DapperContextFactory.Instance).ContextCreator = null;
        _directory.Dispose();
    }

    [Fact]
    public void ProviderFactory_WrapsTheManagedParadoxProvider()
    {
        var factory = new ParadoxProviderFactory();

        Assert.Same(ParadoxClientFactory.Instance, factory.ClientFactory);
        Assert.IsType<ParadoxConnection>(factory.CreateConnection());
        Assert.IsType<ParadoxDataAdapter>(factory.CreateDataAdapter());
        Assert.IsType<ParadoxDatabaseModel>(factory.DatabaseModel);
        Assert.Equal("Paradox.Data.ParadoxClient", factory.ProviderTypeNamespace);
    }

    [Fact]
    public void ProviderFactory_ForwardsTheAdapterRowEvents()
    {
        var factory = new ParadoxProviderFactory();
        var events = new List<string>();
        factory.RowUpdating += (_, e) => events.Add("updating:" + e.StatementType);
        factory.RowUpdated += (_, e) => events.Add("updated:" + e.StatementType);

        using var connection = _directory.OpenConnection();
        using (var create = connection.CreateCommand())
        {
            create.CommandText = "CREATE TABLE Items (Id INTEGER PRIMARY KEY, Name VARCHAR(20))";
            create.ExecuteNonQuery();
        }

        var adapter = (ParadoxDataAdapter)factory.CreateDataAdapter();
        adapter.SelectCommand = new ParadoxCommand("SELECT Id, Name FROM Items", connection);
        using var builder = new ParadoxCommandBuilder(adapter);
        var table = new DataTable("Items");
        adapter.Fill(table);
        table.Rows.Add(1, "one");

        Assert.Equal(1, adapter.Update(table));
        Assert.Equal(new[] { "updating:Insert", "updated:Insert" }, events);
    }

    [Fact]
    public void DatabaseModel_DescribesTheParadoxDialect()
    {
        var model = new ParadoxDatabaseModel();

        Assert.Equal("\"Order Lines\"", model.EncloseInIdentifiers("Order Lines"));
        Assert.Equal("@", model.ParameterPrefix);
        Assert.Equal("255", model.Max);
        Assert.Null(model.IdentityInitializer);
        Assert.Equal("CAST('2024-01-02 03:04:05' AS TIMESTAMP)",
            model.FormatDatetimeAsString!(new DateTime(2024, 1, 2, 3, 4, 5)));
        Assert.IsType<ParadoxDatabaseModel>(model.Clone());
    }

    [Fact]
    public void EnumTypes_MapOntoParadoxFieldTypes()
    {
        var types = new ParadoxDatabaseEnumTypes();

        Assert.Equal(ParadoxDbType.Logical, types.Bool);
        Assert.Equal(ParadoxDbType.Timestamp, types.DateTime);
        Assert.Equal(ParadoxDbType.Long, types.Int32);
        Assert.Equal(ParadoxDbType.Bcd, types.Int64);
        Assert.Equal(ParadoxDbType.Alpha, types.VarChar);
    }

    [Fact]
    public void Use_WithConnectionString_MakesTheFactoryCreateParadoxContexts()
    {
        using var connection = _directory.OpenConnection();
        using (var create = connection.CreateCommand())
        {
            create.CommandText = "CREATE TABLE Registered (Id INTEGER PRIMARY KEY)";
            create.ExecuteNonQuery();
        }

        ParadoxDapperContext.Use(_directory.ConnectionString, typeof(ParadoxConnection).Namespace!);
        using var context = DapperContextFactory.Instance.CreateDapperContext();

        Assert.IsType<ParadoxDapperContext>(context);
        Assert.Contains(context.Schema.TableNames, n => string.Equals(n, "Registered", StringComparison.OrdinalIgnoreCase));
    }
}
