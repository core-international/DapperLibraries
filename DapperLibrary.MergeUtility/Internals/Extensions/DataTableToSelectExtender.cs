#if NET461
extern alias ms;

using DataTable = ms::System.Data.DataTable;
#else
using System.Data;
#endif
using DapperLibrary.Data.ToSelectUtility;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions;

internal static class DataTableToSelectExtender
{
    public static string ToSelect(this DataTable? dataTable, out object[]? values, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(null, out values, false, false, true,
            columnNames);
    }

    public static string ToSelect(this DataTable? dataTable, bool selectIdentity, bool useIdentityInitializer,
        out object[]? values, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(null, out values, selectIdentity,
            useIdentityInitializer, true, columnNames);
    }

    public static string ToSelect(this DataTable? dataTable, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(false, false, columnNames);
    }

    public static string ToSelect(this DapperContext database,
        DataTable? dataTable,
        params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(database, out _, false, false, false,
            columnNames);
    }

    public static string ToSelect(this DapperContext database, DataTable? dataTable, bool selectIdentity,
        bool useIdentityInitializer, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(database, out _,
            selectIdentity,
            useIdentityInitializer, false, columnNames);
    }

    public static string ToSelect(this DapperContext database, DataTable? dataTable, out object[]? values,
        params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(database, out values,
            false, false, true,
            columnNames);
    }

    public static string ToSelect(this DapperContext database, DataTable? dataTable, out object[]? values,
        bool selectIdentity, bool useIdentityInitializer, bool useValues, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(database, out values,
            selectIdentity,
            useIdentityInitializer, useValues, columnNames);
    }

}