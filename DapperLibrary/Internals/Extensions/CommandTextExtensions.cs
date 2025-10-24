using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text.RegularExpressions;
using DapperLibrary.BaseTypes;
using DapperLibrary.Cache;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;
using DapperLibrary.Helpers;

namespace DapperLibrary;

internal static class CommandTextExtensions
{
    public static string GetSelectCommandText<T>(this IDapperContext dapperContext, T value, ref string? tableName)
    {
        var values = new[] { value }.ToDataTable(tableName);
        var primaryKeys = DataTableOperations.EnsurePrimaryKeys(dapperContext, values, null, tableName);
        var name = values.TableName;
        tableName = name;

        string GetValue(string tableName)
        {
            var join = string.Join(", ", values.Columns.Cast<DataColumn>()
                .Select<DataColumn, string>(c => dapperContext.EncloseInIdentifiers(c.ColumnName))
                .ToArray());
            var dictionary = ColumnsToPropertyAssociations.Get<T>();

            var whereClause = string.Join(" AND ", primaryKeys.Select<string, string>(pk => $"{dapperContext.EncloseInIdentifiers(pk)} = {dapperContext.DatabaseModel.ParameterPrefix}{dictionary[pk]}")
                .ToArray());
            var commandText = $"SELECT {join} FROM {dapperContext.EncloseInIdentifiers(tableName)} WHERE {whereClause}";
            return commandText;
        }

        var commandText = CacheUtility.Instance.GetValueFromCache(
            $"{dapperContext.ConnectionString.Current.ConnectionString}_{tableName}_SelectCommandText",
            () => GetValue(name));
        return commandText!;
    }

    public static string? IsCreateAlterOrDropStatement(this IDapperContext dapperContext, DbCommand dbCommand)
    {
        var beginDelimiter = dapperContext.DatabaseModel.BeginDelimiter;
        var endDelimiter = dapperContext.DatabaseModel.EndDelimiter;
        var sqlText = CleanCommandText(dbCommand);

        string beginEsc = Regex.Escape(beginDelimiter);
        string endEsc = Regex.Escape(endDelimiter);

        // Proper order and clean interpolation
        string pattern =
            @"\b(create or alter|create|alter|drop)\b\s+" +           
            @"(table|view)\s+" +                                      
            @"(if\s+exists\s+)?" +                                    
            @$"((?:{beginEsc})?(?:[A-Za-z0-9_]+)(?:{endEsc})?\s*\.\s*)?" + 
            $"(?:{beginEsc})?(?<TableName>[A-Za-z0-9_]+)(?:{endEsc})?";

        var match = Regex.Match(sqlText, pattern, RegexOptions.IgnoreCase);

        return match.Success ? match.Groups["TableName"].Value : null;
    }


    private static string CleanCommandText(DbCommand dbCommand)
    {
        var sqlText = dbCommand.CommandText;
        sqlText = Regex.Replace(sqlText, @"\r\n|\n|\t", " ");

        sqlText = Regex.Replace(sqlText, @" {2,}", " ");

        sqlText = sqlText.Trim();
        return sqlText;
    }
}