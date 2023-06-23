using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Internals.Extensions.Csv;
using SpreadsheetLibrary.Internals.Npoi;

namespace SpreadsheetLibrary.Extensions.Data;

public static class DataTableExtension
{
    public static void ToExcel(this DataTable dataTable, string fileName, string sheetName, bool isXlsx, ILogger? logger = null)
    {
        NpoiHelper.SaveWorksheetToFile(null, sheetName, dataTable, fileName, isXlsx=false, logger);
    }

    public static byte[]? ToExcelByteArray(this DataTable dataTable, string sheetName, bool isXlsx=false, ILogger? logger = null)
    {
        return NpoiHelper.SaveWorksheetToFile(null, sheetName, dataTable, isXlsx, logger);
    }

    public static string ToCsv(this DataTable dataTable, CultureInfo? cultureInfo = null)
    {
        cultureInfo ??= CultureInfo.CurrentCulture;
        StringBuilder stringBuilder = new StringBuilder();
        WriteColumnHeader(cultureInfo, dataTable, stringBuilder);
        foreach (DataRow dr in dataTable.Rows)
        {
            for (var i = 0; i < dataTable.Columns.Count; i++)
            {
                if (!Convert.IsDBNull(dr[i]))
                {
                    var value = Convert.ToString(dr[i], cultureInfo) ?? "";
                    if (value.Contains(cultureInfo.TextInfo.ListSeparator))
                    {
                        if (value.ToLower() == "true")
                        {
                            value = "1";
                        }
                        else if (value.ToLower() == "false")
                        {
                            value = "0";
                        }
                        else
                        {
                            value = cultureInfo.CleanValue(value.Trim());
                        }

                        stringBuilder.Append(value);
                    }
                    else
                    {
                        stringBuilder.AppendFormat(cultureInfo.CleanValue(value.Trim()));
                    }
                }

                if (i < dataTable.Columns.Count - 1)
                {
                    stringBuilder.Append(cultureInfo.TextInfo.ListSeparator);
                }
            }

            stringBuilder.AppendLine();
        }

        return stringBuilder.ToString();
    }

    private static void WriteColumnHeader(this CultureInfo cultureInfo, DataTable dataTable, StringBuilder sw)
    {
        var cleanedName = dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).CleanValues(cultureInfo);
        for (var i = 0; i < cleanedName.Length; i++)
        {
            sw.Append(cleanedName[i]);
            if (i < cleanedName.Length - 1)
            {
                sw.Append(cultureInfo.TextInfo.ListSeparator);
            }
        }

        sw.AppendLine();
    }
}