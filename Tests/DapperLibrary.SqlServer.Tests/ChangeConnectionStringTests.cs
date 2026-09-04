using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Factory;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace DapperLibrary.SqlServer.Tests;

[Collection("Non-Parallel Collection")]
public class ChangeConnectionStringTests
{
    [Fact]
    public void TestCreateDbPatchConnection()
    {
        try
        {
            using var context = MockedSqlDapperContext.GetInstance();
            context.CloseConnection = CloseConnection.WhenDataReaderCloses;
            context.Operations.SetData(
                "IF EXISTS (SELECT * FROM sys.databases WHERE name = 'tmp')drop database tmp");
            var reader = ((DapperContext)context).ConnectionOperations.GetDataReader(DapperContextFactory.Instance.DefaultConnectionStringToRead,
                "IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'tmp')Create database tmp");
            ((DapperContextFactoryInternal)DapperContextFactory.Instance).ConnectionStringPatching += DapperContext_PatchConnectionString;
            var dbName = context.Operations.GetScalar<string>("select DB_NAME()");
            var connectionsCount = ((DapperContext)context).Connections.Count;
            var contains = ((DapperContext)context).Connections.FirstOrDefault().Value[0].Connection.ConnectionString.Contains("tmp");
            Assert.True(dbName == "tmp");
            Assert.True(connectionsCount == 1);
            Assert.True(contains);
        }
        finally
        {
            ((DapperContextFactoryInternal)DapperContextFactory.Instance).ConnectionStringPatching -= DapperContext_PatchConnectionString;
        }
    }

    private void DapperContext_PatchConnectionString(object? sender, ConnectionStringEventArgs e)
    {
        e.ConnectionString += ";Initial Catalog=tmp;";
    }
}