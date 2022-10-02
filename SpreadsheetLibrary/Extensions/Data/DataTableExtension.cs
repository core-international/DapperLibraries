using System.Data;
using System.Globalization;
#if NET40 || NET45
using System;
using System.IO;
#endif
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Extensions.Npoi;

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
    /// <param name="logger">The logger.</param>
    public static void ToWorksheetToFile(this DataTable dataTable, string fileName, string sheetName, ILogger logger)
    {
        NpoiExtensions.SaveWorksheetToFile(null, sheetName, dataTable, fileName, logger);
    }

    /// <summary>
    /// Converts to csv.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="cultureInfo">The culture information.</param>
    /// <param name="sw">The sw.</param>
    public static void ToCsv(this DataTable dataTable, CultureInfo cultureInfo, TextWriter sw)
    {
        WriteColumnHeader(cultureInfo, dataTable, sw);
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
                            value = $"\"{value}\"";
                        }

                        sw.Write(value.Trim());
                    }
                    else
                    {
                        sw.Write(value.Trim());
                    }
                }

                if (i < dataTable.Columns.Count - 1)
                {
                    sw.Write(cultureInfo.TextInfo.ListSeparator);
                }
            }

            sw.Write(sw.NewLine);
        }
    }

    /// <summary>
    /// Writes the column header.
    /// </summary>
    /// <param name="cultureInfo">The culture information.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="sw">The sw.</param>
    private static void WriteColumnHeader(this CultureInfo cultureInfo, DataTable dataTable, TextWriter sw)
    {
        for (var i = 0; i < dataTable.Columns.Count; i++)
        {
            sw.Write(dataTable.Columns[i]);
            if (i < dataTable.Columns.Count - 1)
            {
                sw.Write(cultureInfo.TextInfo.ListSeparator);
            }
        }

        sw.Write(sw.NewLine);
    }

}