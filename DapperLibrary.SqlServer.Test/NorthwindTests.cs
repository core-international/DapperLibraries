using System;
using System.Data;
using System.IO;
using Dapper;
using DapperLibrary.DbContexts;
using NUnit.Framework;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Test.Models;

namespace DapperLibrary.SqlServer.Test
{
    public class NorthwindTests
    {
        [Test]
        public void TestWithNorthwind()
        {
            var combine = Path.Combine(Environment.GetEnvironmentVariable("TEMP")!,"Northwind.mdb");
            if (File.Exists(combine))
            {
                File.Delete(combine);
            }
            var dapperContext = MockedSqlDapperContext.GetInstance(combine);
            dapperContext.CloseConnectionWhenDataReaderCloses();
            var strings = Properties.Resources.Northwind.Split(new[]{"\r\nGO\r\n"}, StringSplitOptions.RemoveEmptyEntries);

            for (var index = 0; index < strings.Length; index++)
            {
                var s = strings[index];
                dapperContext.SetData(s);
            }
            var sql = "select * from Orders where OrderId = @OrderId";
            var product = dapperContext.QuerySingle<Order>(sql, new{ OrderId = 10248 });
            Console.WriteLine($"{product.OrderId} {product.OrderDate}");

            dapperContext.Dispose();
        }
    }
}
