using System.Data.Common;

namespace DapperLibrary.StatementBuilder
{
    public partial class ColumnNamesExtractor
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