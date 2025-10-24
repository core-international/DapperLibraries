using System.Data;
using System.Linq;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;

static class WhereExtension
{
    public static string GetWhereByColumnNames(this IDapperContext dapperContext, DataTable original, params string[] columnNames)
    {
        return GetWhereByColumnNames(dapperContext, original, string.Empty, columnNames);
    }

    internal static string GetWhereByColumnNames(this IDapperContext dapperContext, DataTable original, string whereClause, 
        params string[] columnNames)
    {
        if (string.IsNullOrEmpty(whereClause))
        {
            var dataColumnCollection = columnNames is { Length: > 0 } ? columnNames.Select(pk => 
                original.Columns[pk]).ToArray() : original.Columns.Cast<DataColumn>().ToArray();

            for (var i = 0; i < dataColumnCollection.Length; i++)
            {
                var column = original.Columns[i];
                if (!string.IsNullOrEmpty(whereClause))
                {
                    whereClause += " AND ";
                }
                whereClause += $"({dapperContext.EncloseInIdentifiers(column.ColumnName)}={{{i}}} OR {dapperContext.EncloseInIdentifiers(column.ColumnName)} IS NULL AND {{{i}}} IS NULL)";
            }
        }

        return whereClause;
    }

}