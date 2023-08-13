using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DapperLibrary.BaseTypes;
using SpreadsheetLibrary.Data;

namespace SpreadsheetLibrary.Csv;

public static class ListExtension
{
    public static string? ToCsv<T>(this IEnumerable<T> data, CultureInfo cultureInfo)
    {
        return data.ToList().ToCsv(cultureInfo);
    }

    public static string? ToCsv<T>(this List<T> data, CultureInfo cultureInfo)
    {
        var dataTable = data.ToDataTable();
        if (dataTable.Rows.Count == 0)
        {
            return null;
        }

        var listAsCsv = dataTable.ToCsv(cultureInfo);
        return listAsCsv;
    }
}