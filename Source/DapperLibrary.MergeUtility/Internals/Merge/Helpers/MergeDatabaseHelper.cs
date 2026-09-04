#if NET461
extern alias ms;
using DbParameter = ms::System.Data.Common.DbParameter;
using DataRow = ms::System.Data.DataRow;
using DataRowCollection = ms::System.Data.DataRowCollection;
using DataTable = ms::System.Data.DataTable;
#else
using DbParameter = System.Data.Common.DbParameter;
using DataRow = System.Data.DataRow;
using DataRowCollection = System.Data.DataRowCollection;
using DataTable = System.Data.DataTable;
#endif
using System;
using System.Collections.Generic;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Extensions;
using DapperLibrary.Model;

namespace DapperLibrary.Merge.Helpers;

internal static class MergeDatabaseHelper
{
    public const string ValidUntil = "ValidUntil";

    public static string GetDefaultValidUntil(string columnName)
    {
        if (string.IsNullOrEmpty(columnName))
        {
            columnName = ValidUntil;
        }

        return columnName;
    }

    public static string GetFirstSqlPart(this IDapperContext dataBase, string columnName)
    {
        columnName = GetDefaultValidUntil(columnName);
        return
            GetFirstSqlPart(dataBase, new[] { columnName });
    }

    public static string GetFirstSqlPart(this IDapperContext dataBase, string[] columnNames)
    {
        var s = string.Join(", ",
            columnNames.Select(c =>
                $"{dataBase.DatabaseModel.EncloseInIdentifiers(c)}={dataBase.MergeValueAsString(DateTime.Now.RoundToSeconds())}")
#if NET35
                    .ToArray()
#endif
        );
        return
            $"UPDATE {{0}} SET {s}";
    }

    public static void GetPrimaryKeyParameters(this IDapperContext context, int rowIndex, string[] primaryKeys,
        KeyValuePair<string, object>[] otherFieldValues, DataTable sourceDataTableRows, 
        out DbParameter?[] parameters)
    {
        GetPrimaryKeyParameters(context, rowIndex, primaryKeys, otherFieldValues,
            CollectionWrapper<DataRow>.Create(sourceDataTableRows.Rows), out parameters);
    }

    public static void GetPrimaryKeyParameters(this IDapperContext context, int rowIndex, string[] primaryKeys,
        KeyValuePair<string, object>[] otherFieldValues,
        DataRowCollection? sourceDataTableRows, out DbParameter?[] parameters)
    {
        GetPrimaryKeyParameters(context, rowIndex, primaryKeys, otherFieldValues,
            CollectionWrapper<DataRow>.Create(sourceDataTableRows), out parameters);
    }

    public static void GetPrimaryKeyParameters(this IDapperContext context, int rowIndex,
        string[] primaryKeys,
        KeyValuePair<string, object>[] otherFieldValues,
        CollectionWrapper<DataRow>? sourceDataTableRows, out DbParameter?[] parameters)
    {
        parameters = new DbParameter?[primaryKeys.Length];
        var index = 0;
        for (var i = 0; i < primaryKeys.Length; i++)
        {
            var found = false;
            foreach (var t in otherFieldValues)
            {
                if (t.Key == primaryKeys[index])
                {
                    parameters[i] =
                        ((DapperContext)context).ParameterUtility.GetParameter(primaryKeys[index], default, t.Value);
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                parameters[i] =
                    ((DapperContext)context).ParameterUtility.GetParameter(
                        primaryKeys[index], default,
                        sourceDataTableRows?[rowIndex][primaryKeys[index]]);
                index++;
            }
        }
    }

    public static void GetPrimaryKeyParameters(this IDapperContext context, int rowIndex, string[] primaryKeys,
        KeyValuePair<string, object>[] otherFieldValues, DataRow[] sourceDataTableRows, 
        out DbParameter?[] parameters)
    {
        GetPrimaryKeyParameters(context, rowIndex, primaryKeys, otherFieldValues,
            CollectionWrapper<DataRow>.Create(sourceDataTableRows), out parameters);
    }

}