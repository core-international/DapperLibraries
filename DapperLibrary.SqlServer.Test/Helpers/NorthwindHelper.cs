using System;
using System.IO;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Test.Properties;

namespace DapperLibrary.SqlServer.Test.Helpers;

public static class NorthwindHelper
{
    public static IDapperContext CreateNorthwindInMemory()
    {
        var combine = Path.Combine(Environment.GetEnvironmentVariable("TEMP")!,"Northwind.mdb");
        if (File.Exists(combine))
        {
            File.Delete(combine);
        }
        var dapperContext = MockedSqlDapperContext.GetInstance(combine);
        dapperContext.CloseConnectionWhenDataReaderCloses();
        var strings = Resources.Northwind.Split(new[]{"\r\nGO\r\n"}, StringSplitOptions.RemoveEmptyEntries);

        for (var index = 0; index < strings.Length; index++)
        {
            var s = strings[index];
            dapperContext.SetData(s);
        }

        return dapperContext;
    }
}