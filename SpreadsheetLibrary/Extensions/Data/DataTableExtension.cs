using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using SpreadsheetLibrary.Diagnostics;
using SpreadsheetLibrary.Excel;
using SpreadsheetLibrary.Extensions.Csv;
using SpreadsheetLibrary.Npoi;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace SpreadsheetLibrary.Data;

extern alias bt;

public static class DataTableExtension
{
    public static IProcess Process { get; set; } = new ProcessWrapper();

    extension(DataTable table)
    {
        public Process? ShowTableAsExcel(bool waitExit = false)
        {
            return table.ShowTableAsExcel(null, waitExit);
        }

        public Process? ShowTableAsExcel(Action<Process>? workWithProcess, bool waitExit = false)
        {
            var fileName = Path.Combine(Environment.GetEnvironmentVariable("Temp")!, $"{table.TableName}.xls");
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }
            table.ToExcel(fileName);
            DeleteUtility.RegisterFileForDeletion(fileName);
            Process? processValue = null;
            var started = false;
            var t = new Thread(() =>
            {
                var info = new ProcessStartInfo(fileName)
                {
                    UseShellExecute = true
                };
                processValue = Process.Start(info);
                workWithProcess?.Invoke(processValue!);
                started = true;
                try
                {
                    processValue?.WaitForExit();
                }
                catch (Exception e)
                {
                    bt::System.Diagnostics.LoggerFactoryContainer.Instance.LoggerFactory.GetLogger().Log(bt::System.Diagnostics.DiagnosticLevel.Error,e,e.ToString(), null);
                }

                try
                {
                    File.Delete(fileName);
                }
                catch (Exception e)
                {
                    bt::System.Diagnostics.LoggerFactoryContainer.Instance.LoggerFactory.GetLogger().Log(bt::System.Diagnostics.DiagnosticLevel.Error, e, e.ToString(), null);
                }
            })
            {
                IsBackground = true
            };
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

        public void ToExcel(string fileName, ILogger? logger = null)
        {
            table.ToExcel(fileName, table.TableName, Path.GetExtension(fileName).ToLower() == ".xlsx", logger);
        }

        public void ToExcel(string fileName, bool isXlsx, ILogger? logger = null)
        {
            table.ToExcel(fileName, table.TableName, isXlsx, logger);
        }

        public void ToExcel(string fileName, string sheetName, ILogger? logger = null)
        {
            NpoiHelper.SaveWorksheetToFile(null, sheetName, table, fileName, Path.GetExtension(fileName).ToLower() == ".xlsx", logger);
        }

        public void ToExcel(string fileName, string sheetName, bool isXlsx, ILogger? logger = null)
        {
            NpoiHelper.SaveWorksheetToFile(null, sheetName, table, fileName, isXlsx, logger);
        }

        public byte[]? ToExcelByteArray(string sheetName, bool isXlsx = false, ILogger? logger = null)
        {
            return NpoiHelper.SaveWorksheetToFile(null, sheetName, table, isXlsx, logger);
        }
    }

    public static string ToCsv(this DataTable? dataTable, CultureInfo? cultureInfo = null)
    {
        cultureInfo ??= CultureInfo.CurrentCulture;
        var stringBuilder = new StringBuilder();
        WriteColumnHeader(cultureInfo, dataTable, stringBuilder);
        if (dataTable != null)
        {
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
        }

        return stringBuilder.ToString();
    }

    private static void WriteColumnHeader(this CultureInfo cultureInfo, DataTable? dataTable, StringBuilder sw)
    {
        var cleanedName = dataTable?.Columns.Cast<DataColumn>().Select(c => c.ColumnName).CleanValues(cultureInfo);
        for (var i = 0; i < (cleanedName?.Length ?? 0); i++)
        {
            sw.Append(cleanedName![i]);
            if (i < cleanedName.Length - 1)
            {
                sw.Append(cultureInfo.TextInfo.ListSeparator);
            }
        }

        sw.AppendLine();
    }
}