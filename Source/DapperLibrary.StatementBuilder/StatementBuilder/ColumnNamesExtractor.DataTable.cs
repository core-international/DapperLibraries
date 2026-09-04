using System;
using System.Data;

namespace DapperLibrary.StatementBuilder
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
                // WritableTuple<,> is a reference type, so the slots of a freshly allocated array are
                // null: each pair has to be created before its name can be set.
                tableContainingNamesColumnNames[i] =
                    new WritableTuple<string, object>(tableContainingNames.Columns[i].ColumnName, null);
            }

            return ExtractDefaultColumnNames(tableContainingNamesColumnNames);
        }
    }
}