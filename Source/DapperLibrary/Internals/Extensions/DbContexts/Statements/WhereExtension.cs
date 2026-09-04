using System.Data;
using System.Linq;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts;

internal static class WhereExtension
{
    extension(IDapperContext dapperContext)
    {
        public string GetWhereByColumnNames(DataTable original, params string[] columnNames)
        {
            return GetWhereByColumnNames(dapperContext, original, string.Empty, columnNames);
        }

        internal string GetWhereByColumnNames(DataTable original, string whereClause, 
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

                    var encloseInIdentifiers = dapperContext.DatabaseModel.EncloseInIdentifiers(column.ColumnName);
                    whereClause += $"({encloseInIdentifiers}={{{i}}} OR " +
                                   $"{encloseInIdentifiers} IS NULL AND {{{i}}} IS NULL)";
                }
            }

            return whereClause;
        }
    }
}