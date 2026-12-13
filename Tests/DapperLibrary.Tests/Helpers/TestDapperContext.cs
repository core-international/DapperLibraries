using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Schemas;
using DapperLibrary.Factory;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Model;
using DapperLibrary.SqlServer;
using DapperLibrary.SqlServer.DbContexts;
using NSubstitute;
using System.Data;
using System.Data.Common;

#pragma warning disable CS8620

namespace DapperLibrary.Tests.Helpers;

internal class TestDapperSchema: DapperSchema
{
    private readonly TestDapperContext testDapperContext;

    public TestDapperSchema(DapperContext dapperContext, TestDapperContext testDapperContext)
        : base(dapperContext)
    {
        this.testDapperContext = testDapperContext;
    }
    public override DataTable GetSchemaTable(string? tableName, out string cacheKey)
    {
        if (testDapperContext.DataTable != null)
        {
            cacheKey = string.Empty;
            return testDapperContext.DataTable;
        }
        return base.GetSchemaTable(tableName, out cacheKey);
    }

    protected internal override DataTable GetSchemaTable(string connectionStringName, string? tableName, out string cacheKey)
    {
        if (testDapperContext.DataTable != null)
        {
            return GetSchemaTable(tableName, out cacheKey);
        }
        return base.GetSchemaTable(connectionStringName, tableName, out cacheKey);
    }
}

public class TestDapperContext : SqlDapperContext
{
    public DataTable? DataTable { get; set; }

    protected static MockedSqlDapperContext<TestDapperContext> MockedSqlDapperContext { get; } = new();

    public DbDataReader? DbDataReader { get; set; }

    public string ConnectionStringName { get; set; } = null!;

    public override DbConnection CreateConnection()
    {
        if (Connection != null)
        {
            return Connection;
        }
        return base.CreateConnection();
    }

    public static DapperContext? GetInstance(DbConnection connection)
    {
        Connection = connection;
        return GetInstance();
    }

    public static DbConnection Connection { get; set; } = null!;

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

    public static DapperContext? GetInstance(DataTable? dataTable = null)
    {
        var mockedSqlDapperContext = new MockedSqlDapperContext<TestDapperContext>();
        var instance = (object)mockedSqlDapperContext.GetInstance()!;
        using var context = (TestDapperContext)instance;
        context.DataTable = dataTable;
        var dapperContext = (DapperContext)instance;
        dapperContext.DapperSchema = new TestDapperSchema(dapperContext, context);
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && dapperContext != null)
        {
            ((DapperContext)dapperContext).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
        }

        return dapperContext;
    }

    internal static DapperContext? GetInstance(Behavior behavior)
    {
        var instance = (object)new MockedSqlDapperContext<TestDapperContext>().GetInstance()!;
        using var context = (TestDapperContext)instance;
        context.Behavior = behavior;
        var dapperContext = (DapperContext)instance;
        dapperContext.DapperSchema = new TestDapperSchema(dapperContext, context);
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && dapperContext != null)
        {
            ((DapperContext)dapperContext).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
        }

        return dapperContext;
    }

    public static DapperContext? GetInstance(DbDataReader? dbDataReader)
    {
        var instance = (object)new MockedSqlDapperContext<TestDapperContext>().GetInstance()!;
        using var context = (TestDapperContext)instance;
        context.DbDataReader = dbDataReader;
        var dapperContext = (DapperContext)instance;
        dapperContext.DapperSchema = new TestDapperSchema(dapperContext, context);
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && dapperContext != null)
        {
            ((DapperContext)dapperContext).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
        }

        return dapperContext;
    }

    public static DapperContext? GetInstance(string connectionStringName)
    {
        var instance = (object)new MockedSqlDapperContext<TestDapperContext>().GetInstance()!;
        using var context = (TestDapperContext)instance;
        context.ConnectionStringName = connectionStringName;
        var dapperContext = (DapperContext)instance;
        dapperContext.DapperSchema = new TestDapperSchema(dapperContext, context);
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && dapperContext != null)
        {
            ((DapperContext)dapperContext).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
        }

        return dapperContext;
    }

    public static IDapperContext? GetMockedDapperContext()
    {
        var context = Substitute.ForPartsOf<TestDapperContext>();
        var dbConnection = Substitute.For<DbConnection>();
        var dbCommand = Substitute.For<DbCommand>();
        dbCommand.CommandText.Returns("SELECT * FROM TEST_TABLE");
        dbCommand.Parameters.Returns(Substitute.For<DbParameterCollection>());
        dbConnection.CreateCommand().Returns(dbCommand);
        context.CreateConnection(Arg.Any<string>()).Returns(dbConnection);
        var databaseModel = (IDatabaseModel)new SqlProviderFactory().DatabaseModel;
        context.DatabaseModel = databaseModel;
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && context != null)
        {
            ((DapperContext)context).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(context.DatabaseModel);
        }

        return context;
    }
}