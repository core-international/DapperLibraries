using System.Linq;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Model;
using NUnit.Framework;

namespace DapperLibrary.SqlServer.Test
{
    public class ChangeConnectionStringTests
    {
        [Test]
        public void TestCreateDbPatchConnection()
        {
            var dapperContext = MockedSqlDapperContext.GetInstance();
            dapperContext.CloseConnectionWhenDataReaderCloses();
            dapperContext.SetData(
                "IF EXISTS (SELECT * FROM sys.databases WHERE name = 'tmp')drop database tmp");
            dapperContext.GetDataReaderWithConnection("DefaultConnection",
                "IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'tmp')Create database tmp");
            dapperContext.PatchConnectionString += DapperContext_PatchConnectionString;
            var dbName=dapperContext.GetScalar<string>( "select DB_NAME()");
            var connectionsCount = dapperContext.Connections.Count;
            var contains = dapperContext.Connections.FirstOrDefault().Value[0].Item1.ConnectionString.Contains("tmp");
            dapperContext.Dispose();
            Assert.That(dbName == "tmp");
            Assert.That(connectionsCount == 1);
            Assert.That(contains);
        }

        private void DapperContext_PatchConnectionString(object sender, ConnectionStringEventArgs e)
        {
            e.ConnectionString += ";Initial Catalog=tmp;";
        }
    }
}