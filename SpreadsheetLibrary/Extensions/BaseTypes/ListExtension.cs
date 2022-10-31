using System.Collections.Generic;
using System.Globalization;
using DapperLibrary.Extensions.BaseTypes;
using SpreadsheetLibrary.Extensions.Data;

namespace SpreadsheetLibrary.Extensions.BaseTypes;

public static class ListExtension
{
    public static string? GetListAsCsv<T>(this List<T> data, CultureInfo cultureInfo)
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