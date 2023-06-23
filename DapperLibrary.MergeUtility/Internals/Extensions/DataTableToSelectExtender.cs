using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals.Data.ToSelectUtility;
using DapperLibrary.Internals.Interfaces.Data;

namespace DapperLibrary.Internals.Extensions;

internal static class DataTableToSelectExtender
{
    public static string TableToSelect(DapperContext database, ref ITableMetadata[] schemaFromSelect,
        IToSelectUtility toSelectUtility, DataTable dataTable, string tableName, bool useParameters,
        out object[] values)
    {
        return DataTableToSelectHelper.TableToSelect(database, ref schemaFromSelect, toSelectUtility, dataTable, tableName, useParameters, out values);
    }

    public static string ToSelect(this DataTable dataTable, out object[] values, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(null, out values, false, false, true,
            columnNames);
    }

    public static string ToSelect(this DataTable dataTable, bool selectIdentity, bool useIdentityInitializer,
        out object[] values, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(null, out values, selectIdentity,
            useIdentityInitializer, true, columnNames);
    }

    public static string ToSelect(this DataTable dataTable, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(false, false, columnNames);
    }

    public static string ToSelect(this DataTable dataTable, bool selectIdentity, bool useIdentityInitializer,
        params string[] columnNames)
    {
        return DataTableToSelectUtility.ToSelect(dataTable, selectIdentity, useIdentityInitializer, columnNames);
    }

    public static string ToSelect(this DapperContext database,
        DataTable dataTable,
        params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(database, out _, false, false, false,
            columnNames);
    }

    public static string ToSelect(this DapperContext database, DataTable dataTable, bool selectIdentity,
        bool useIdentityInitializer, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(database, out _,
            selectIdentity,
            useIdentityInitializer, false, columnNames);
    }

    public static string ToSelect(this DapperContext database, DataTable dataTable, out object[] values,
        params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(database, out values,
            false, false, true,
            columnNames);
    }

    public static string ToSelect(this DapperContext database, DataTable dataTable, out object[] values,
        bool selectIdentity, bool useIdentityInitializer, bool useValues, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelect(database, out values,
            selectIdentity,
            useIdentityInitializer, useValues, columnNames);
    }

    public static string ToSelectAdding(this DataTable dataTable, string beforeStart, string beforeEnd,
        params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelectAdding(false, false, beforeStart, beforeEnd,
            columnNames);
    }

    public static string ToSelectAdding(this DataTable dataTable, bool selectIdentity,
        bool useIdentityInitializer, string beforeStart, string beforeEnd, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelectAdding(selectIdentity,
            useIdentityInitializer, beforeStart, beforeEnd, columnNames);
    }

    public static string ToSelectWithParameters(this DataTable dataTable, out DbParameter[] dbParameters,
        params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable)
            .ToSelectWithParameters(out dbParameters, columnNames);
    }

    public static string ToSelectWithParameters(this DataTable dataTable, bool selectIdentity,
        bool useIdentityInitializer, out DbParameter[] dbParameters, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelectWithParameters(selectIdentity,
            useIdentityInitializer, out dbParameters, columnNames);
    }

    public static string ToSelectWithParameters(this DapperContext database,
        DataTable dataTable,
        out DbParameter[] dbParameters, params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelectWithParameters(database,
            out dbParameters, columnNames);
    }

    public static string ToSelectWithParameters(this DapperContext database,
        DataTable dataTable,
        bool selectIdentity, bool useIdentityInitializer, out DbParameter[] dbParameters,
        params string[] columnNames)
    {
        return DataTableToSelectUtility.GetInstance(dataTable).ToSelectWithParameters(database,
            selectIdentity, useIdentityInitializer, out dbParameters, columnNames);
    }
}