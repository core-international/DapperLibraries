using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Internals.Extensions.Csv;
using SpreadsheetLibrary.Internals.Npoi;

namespace SpreadsheetLibrary.Extensions.Data;

/// <summary>
///     DataTableExtension class.
/// </summary>
public static class DataTableExtension
{
    /// <summary>
    ///     Saves the worksheet to file.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="fileName">Name of the file.</param>
    /// <param name="sheetName">Name of the sheet.</param>
    /// <param name="isXlsx"></param>
    /// <param name="logger">The logger.</param>
    public static void ToExcel(this DataTable dataTable, string fileName, string sheetName, bool isXlsx, ILogger? logger = null)
    {
        NpoiHelper.SaveWorksheetToFile(null, sheetName, dataTable, fileName, isXlsx=false, logger);
    }

    /// <summary>
    ///     Saves the worksheet to file.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="fileName">Name of the file.</param>
    /// <param name="sheetName">Name of the sheet.</param>
    /// <param name="logger">The logger.</param>
    public static byte[]? ToExcelByteArray(this DataTable dataTable, string sheetName, bool isXlsx=false, ILogger? logger = null)
    {
        return NpoiHelper.SaveWorksheetToFile(null, sheetName, dataTable, isXlsx, logger);
    }

    /// <summary>
    /// Converts to csv.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="cultureInfo">The culture information.</param>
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

    /// <summary>
    /// Writes the column header.
    /// </summary>
    /// <param name="cultureInfo">The culture information.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="sw">The sw.</param>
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