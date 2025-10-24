using System.Linq;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class ChangeConnectionStringTests
{
    [Fact]
    public void TestCreateDbPatchConnection()
    {
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        dapperContext.CloseConnectionWhenDataReaderCloses();
        dapperContext.SetData(
            "IF EXISTS (SELECT * FROM sys.databases WHERE name = 'tmp')drop database tmp");
        dapperContext.GetDataReaderWithConnection("DefaultConnection",
            "IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'tmp')Create database tmp");
        dapperContext.PatchConnectionString += DapperContext_PatchConnectionString;
        var dbName=dapperContext.GetScalar<string>( "select DB_NAME()");
        var connectionsCount = dapperContext.Connections.Count;
        var contains = dapperContext.Connections.FirstOrDefault().Value[0].Item1.ConnectionString.Contains("tmp");
        Assert.True(dbName == "tmp");
        Assert.True(connectionsCount == 1);
        Assert.True(contains);
    }

    private void DapperContext_PatchConnectionString(object sender, ConnectionStringEventArgs e)
    {
        e.ConnectionString += ";Initial Catalog=tmp;";
    }
}