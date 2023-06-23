using System;
using DapperLibrary.Interfaces.DataAccess.StatementBuilder;

namespace DapperLibrary.DataAccess.StatementBuilder
{
    public partial class ColumnNamesExtractor : IColumnNamesExtractor
    {
        private ColumnNamesExtractor()
        {
        }

        public static IColumnNamesExtractor Instance { get; } = new ColumnNamesExtractor();

        public string[] ExtractDefaultColumnNames(string[] tableContainingNamesColumnNames)
        {
            var columnsToUseInWhere = new string[tableContainingNamesColumnNames.Length];
            for (var i = 0; i < tableContainingNamesColumnNames.Length; i++)
            {
                columnsToUseInWhere[i] = tableContainingNamesColumnNames[i];
            }

            return columnsToUseInWhere;
        }

        public WritableTuple<string, object>[] ExtractDefaultColumnNames(
            WritableTuple<string, object>[] tableContainingNamesColumnNames)
        {
            var columnsToUseInWhere = new WritableTuple<string, object>[tableContainingNamesColumnNames.Length];
            for (var i = 0; i < tableContainingNamesColumnNames.Length; i++)
            {
                columnsToUseInWhere[i] = tableContainingNamesColumnNames[i];
            }

            return columnsToUseInWhere;
        }
    }
}