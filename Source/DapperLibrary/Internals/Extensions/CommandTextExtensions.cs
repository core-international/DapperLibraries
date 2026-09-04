using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text.RegularExpressions;
using DapperLibrary.Cache;
using DapperLibrary.Data;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Data;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary;

internal static class CommandTextExtensions
{
    extension(IDapperContext context)
    {
        public string GetSelectCommandText<T>(T value, ref string? tableName)
        {
            var values = new[] { value }.ToDataTable(tableName);
            var primaryKeys = DataTableOperationsInternal.EnsurePrimaryKeys(context, values, null, tableName);
            var name = values.TableName;
            tableName = name;

            string GetValue(string tableName)
            {
                var join = string.Join(", ", values.Columns.Cast<DataColumn>()
                    .Select<DataColumn, string>(c => context.DatabaseModel.EncloseInIdentifiers(c.ColumnName))
                    .ToArray());
                var dictionary = ColumnsToPropertyAssociations.Get<T>();

                var whereClause = string.Join(" AND ", primaryKeys.Select<string, string>(pk => $"{context.DatabaseModel.EncloseInIdentifiers(pk)} = {context.DatabaseModel.ParameterPrefix}{dictionary[pk]}")
                    .ToArray());
                var commandText = $"SELECT {join} FROM {context.DatabaseModel.EncloseInIdentifiers(tableName)} WHERE {whereClause}";
                return commandText;
            }

            var commandText = CacheUtility.Instance.GetValueFromCache(
                $"{((DapperContext)context).ConnectionStrings.Current.ConnectionString}_{tableName}_SelectCommandText",
                () => GetValue(name));
            return commandText!;
        }

        public string? IsCreateAlterOrDropStatement(DbCommand dbCommand)
        {
            var beginDelimiter = context.DatabaseModel.BeginDelimiter;
            var endDelimiter = context.DatabaseModel.EndDelimiter;
            var sqlText = CleanCommandText(dbCommand);

            var beginEsc = Regex.Escape(beginDelimiter);
            var endEsc = Regex.Escape(endDelimiter);

            // Proper order and clean interpolation
            var pattern =
                @"\b(create or alter|create|alter|drop)\b\s+" +           
                @"(table|view)\s+" +                                      
                @"(if\s+exists\s+)?" +                                    
                @$"((?:{beginEsc})?(?:[A-Za-z0-9_]+)(?:{endEsc})?\s*\.\s*)?" + 
                $"(?:{beginEsc})?(?<TableName>[A-Za-z0-9_]+)(?:{endEsc})?";

            var match = Regex.Match(sqlText, pattern, RegexOptions.IgnoreCase);

            return match.Success ? match.Groups["TableName"].Value : null;
        }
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