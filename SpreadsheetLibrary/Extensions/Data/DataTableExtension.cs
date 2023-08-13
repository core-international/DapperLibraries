using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using SpreadsheetLibrary.Excel;
using SpreadsheetLibrary.Extensions.Csv;
using SpreadsheetLibrary.Npoi;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace SpreadsheetLibrary.Data;

public static class DataTableExtension
{
    public static Process? ShowTableAsExcel(this DataTable table, bool waitExit = false)
    {
        var fileName = Path.Combine(Environment.GetEnvironmentVariable("Temp")!, $"{table.TableName}.xls");
        if ((File.Exists(fileName)))
        {
            File.Delete(fileName);
        }
        table.ToExcel(fileName);
        DeleteUtility.RegisterFileForDeletion(fileName);
        Process? processValue=null;
        bool started=false;
        var t = new Thread(() =>
        {
            var info = new ProcessStartInfo(fileName);
            info.UseShellExecute = true;
            processValue = Process.Start(info);
            started = true;
            processValue?.WaitForExit();
            File.Delete(fileName);
        });
        t.IsBackground = true;
        t.Start();
        if (waitExit)
        {
            t.Join();
        }

        while (!started)
        {
            Thread.Sleep(100);
        }

        return processValue;
    }

    public static void ToExcel(this DataTable dataTable, string fileName, string sheetName, bool isXlsx, ILogger? logger = null)
    {
        NpoiHelper.SaveWorksheetToFile(null, sheetName, dataTable, fileName, isXlsx, logger);
    }

    public static byte[]? ToExcelByteArray(this DataTable dataTable, string sheetName, bool isXlsx = false, ILogger? logger = null)
    {
        return NpoiHelper.SaveWorksheetToFile(null, sheetName, dataTable, isXlsx, logger);
    }

    public static string ToCsv(this DataTable? dataTable, CultureInfo? cultureInfo = null)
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
                    var value = Convert.ToString(dr[i], cultureInfo) ?? string.Empty;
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

    private static void WriteColumnHeader(this CultureInfo cultureInfo, DataTable? dataTable, StringBuilder sw)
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