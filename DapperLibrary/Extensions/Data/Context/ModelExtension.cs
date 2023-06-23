using System;
using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Manipulation;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Extensions.Data.Context;

public static class DapperExtension
{
    public static string RemoveIdentifiers(this DapperContext context, string? value)
    {
        return context.DatabaseModel.RemoveIdentifiers(value);
    }

    public static string MakeList(this DapperContext context, DataColumn[] columns, int maxColumnLength,
        Func<string, int, string>? makeSafe = null)
    {
        return context.DatabaseModel.MakeList(columns, maxColumnLength, makeSafe);
    }

    public static string MakeList(this DapperContext context, DataColumnCollection columns,
        Func<string, string> mappedColumnType,
        int maxColumnLength, string textType, Func<DataColumn, string>? getTypeFor = null,
        Func<string, int, string>? makeSafe = null)
    {
        return context.DatabaseModel.MakeList(columns, mappedColumnType, maxColumnLength, textType, out _, getTypeFor, makeSafe);
    }

    public static string MakeList(this DapperContext context, DataColumnCollection columns,
        Func<string, string> mappedColumnType,
        int maxColumnLength, string textType, out string[] columnDefinitions,
        Func<DataColumn, string>? getTypeFor = null,
        Func<string, int, string>? makeSafe = null)
    {
        return context.DatabaseModel.MakeList(columns, mappedColumnType, maxColumnLength, textType, out columnDefinitions, getTypeFor, makeSafe);
    }

    public static string GetCreateTableSql(this DapperContext context, DataTable table, int primaryKeySize,
        ILogger? logger = null)
    {
        return context.DatabaseModel.GetCreateTableSql(table, primaryKeySize, logger);
    }

    public static void DumpRowsInState(this DapperContext context, DataTable dataTable, ILogger? logger,
        DataRowState dataRowState)
    {
        context.DatabaseModel.DumpRowsInState(dataTable, logger, dataRowState);
    }

    public static string EncloseInIdentifiers(this DapperContext context, string? name)
    {
        return context.DatabaseModel.EncloseInIdentifiers(name);
    }

    public static string MakeSafe(this DapperContext context, string? inputValue, int maxColumnLength,
        bool firstLetterUppercase)
    {
        return context.DatabaseModel.MakeSafe(inputValue, maxColumnLength, firstLetterUppercase);
    }


}