using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer;
using DapperLibrary.SqlServer.DbContexts;
using NSubstitute;

namespace DapperLibrary.Test.Helpers;

public class TestDapperContext : SqlDapperContext
{
    public DataTable? DataTable { get; set; }

    protected static MockedSqlDapperContext<TestDapperContext> MockedSqlDapperContext { get; } = new();

    public DbDataReader? DbDataReader { get; set; }

    public string ConnectionStringName { get; set; }

    public override DbConnection CreateConnection()
    {
        if (Connection != null)
        {
            return Connection;
        }
        return base.CreateConnection();
    }

    public static DapperContext GetInstance(DbConnection connection)
    {
        Connection = connection;
        return GetInstance();
    }

    public static DbConnection Connection { get; set; }

    public override DbConnection CreateConnection(string connectionStringName)
    {
        if (DbDataReader != null || ConnectionStringName != null)
        {
            var connection = Substitute.For<DbConnection>();
            var command = Substitute.For<DbCommand>();
            command.Parameters.Returns(Substitute.For<DbParameterCollection>());
            connection.CreateCommand().Returns(command);
            command.ExecuteReaderAsync(Arg.Any<CancellationToken>()).Returns(DbDataReader.FromResult());
            return connection;
        }

        return base.CreateConnection(connectionStringName);
    }

    public static DapperContext GetInstance(DataTable? dataTable = null)
    {
        var instance = (object)new MockedSqlDapperContext<TestDapperContext>().GetInstance();
        using var context = (TestDapperContext)instance;
        context.DataTable = dataTable;
        return (DapperContext)instance;
    }

    internal static DapperContext GetInstance(CommandBehaviorHandler commandBehaviorHelper)
    {
        var instance = (object)new MockedSqlDapperContext<TestDapperContext>().GetInstance();
        using var context = (TestDapperContext)instance;
        ((IDapperContextInternal)context).CommandBehaviorHelper = commandBehaviorHelper;
        return (DapperContext)instance;
    }

    public static DapperContext GetInstance(DbDataReader? dbDataReader)
    {
        var instance = (object)new MockedSqlDapperContext<TestDapperContext>().GetInstance();
        using var context = (TestDapperContext)instance;
        context.DbDataReader = dbDataReader;
        return (DapperContext)instance;
    }

    public static DapperContext GetInstance(string connectionStringName)
    {
        var instance = (object)new MockedSqlDapperContext<TestDapperContext>().GetInstance();
        using var context = (TestDapperContext)instance;
        context.ConnectionStringName = connectionStringName;
        return (DapperContext)instance;
    }

    public override DataTable GetSchemaTable(string tableName, out string cacheKey)
    {
        if (DataTable != null)
        {
            cacheKey = string.Empty;
            return DataTable;
        }

        return base.GetSchemaTable(tableName, out cacheKey);
    }

    public static IDapperContext GetMockedDapperContext()
    {
        using var context = Substitute.For<IDapperContext>();
        var dbConnection = Substitute.For<DbConnection>();
        var dbCommand = Substitute.For<DbCommand>();
        dbCommand.CommandText.Returns("SELECT * FROM TEST_TABLE");
        dbCommand.Parameters.Returns(Substitute.For<DbParameterCollection>());
        dbConnection.CreateCommand().Returns(dbCommand);
        context.CreateConnection(Arg.Any<string>()).Returns(dbConnection);
        var databaseModel = new SqlProviderFactory().DatabaseModel;
        context.DatabaseModel.Returns(databaseModel);
        return context;
    }
}