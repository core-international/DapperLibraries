using System;
using System.Data;
using System.Data.Common;

namespace DapperLibrary.Interfaces.DataAccess.StatementBuilder
{
    public interface IColumnNamesExtractor
    {
        string[] ExtractDefaultColumnNames(string[] tableContainingNamesColumnNames);

        WritableTuple<string, object>[] ExtractDefaultColumnNames(
            WritableTuple<string, object>[] tableContainingNamesColumnNames);

        string[] ExtractDefaultColumnNames(DbDataReader tableContainingNames);

        string[] ExtractDefaultColumnNames(DataRow rowContainingNames);

        string[] ExtractDefaultColumnNames(DataTable tableContainingNames);

        WritableTuple<string, object>[] ExtractDefaultColumnNamesAsDuet(DataRow rowContainingNames);

        WritableTuple<string, object>[] ExtractDefaultColumnNamesAsDuet(DataTable tableContainingNames);
    }
}