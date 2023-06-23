using System;
using System.Data;

namespace DapperLibrary.DataAccess.StatementBuilder
{
    public partial class ColumnNamesExtractor
    {
        public string[] ExtractDefaultColumnNames(DataRow rowContainingNames)
        {
            return ExtractDefaultColumnNames(rowContainingNames.Table);
        }

        public string[] ExtractDefaultColumnNames(DataTable tableContainingNames)
        {
            var tableContainingNamesColumnNames = new string[tableContainingNames.Columns.Count];
            for (var i = 0; i < tableContainingNames.Columns.Count; i++)
            {
                tableContainingNamesColumnNames[i] = tableContainingNames.Columns[i].ColumnName;
            }

            return ExtractDefaultColumnNames(tableContainingNamesColumnNames);
        }

        public WritableTuple<string, object>[] ExtractDefaultColumnNamesAsDuet(DataRow rowContainingNames)
        {
            return ExtractDefaultColumnNamesAsDuet(rowContainingNames.Table);
        }

        public WritableTuple<string, object>[] ExtractDefaultColumnNamesAsDuet(DataTable tableContainingNames)
        {
            var tableContainingNamesColumnNames =
                new WritableTuple<string, object>[tableContainingNames.Columns.Count];
            for (var i = 0; i < tableContainingNames.Columns.Count; i++)
            {
                tableContainingNamesColumnNames[i].Item1 = tableContainingNames.Columns[i].ColumnName;
            }

            return ExtractDefaultColumnNames(tableContainingNamesColumnNames);
        }
    }
}