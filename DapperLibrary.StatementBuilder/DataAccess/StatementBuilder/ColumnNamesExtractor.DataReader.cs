using System.Data.Common;
using DapperLibrary.Interfaces.DataAccess.StatementBuilder;

namespace DapperLibrary.DataAccess.StatementBuilder
{
    public partial class ColumnNamesExtractor : IColumnNamesExtractor
    {
        public string[] ExtractDefaultColumnNames(DbDataReader tableContainingNames)
        {
            var columnsToUseInWhere = new string[tableContainingNames.FieldCount];
            for (var i = 0; i < tableContainingNames.FieldCount; i++)
            {
                columnsToUseInWhere[i] = tableContainingNames.GetName(i);
            }

            return columnsToUseInWhere;
        }
    }
}