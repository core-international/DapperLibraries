using DapperLibrary.DbContexts;
using DapperLibrary.Factory;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Tests.Properties;
using System;
using System.IO;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace DapperLibrary.SqlServer.Tests.Helpers;

public static class NorthwindHelper
{
    public static IDapperContext? CreateNorthwindInMemory()
    {
        var combine = Path.Combine(Environment.GetEnvironmentVariable("TEMP")!, "Northwind.mdb");
        if (File.Exists(combine))
        {
            File.Delete(combine);
        }
        var dapperContext = MockedSqlDapperContext.GetInstance(combine);
        dapperContext.CloseConnection = CloseConnection.WhenDataReaderCloses;
        var strings = Resources.Northwind.Split(new[] { "\r\nGO\r\n" }, StringSplitOptions.RemoveEmptyEntries);

        for (var index = 0; index < strings.Length; index++)
        {
            var s = strings[index];
            dapperContext.Operations.SetData(s);
        }
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && dapperContext != null)
        {
            ((DapperContext)dapperContext).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
        }

        return dapperContext;
    }
}