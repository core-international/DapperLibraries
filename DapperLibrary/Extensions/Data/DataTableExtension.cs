using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Statements;
#if NETSTANDARD || NET45 || NET40
using Microsoft.Extensions.Logging;
using ILogger = Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

namespace DapperLibrary.Extensions.Data;

/// <summary>
///     DataTableExtension class.
/// </summary>
public static class DataTableExtension
{
    /// <summary>
    ///     Clones the name of the with.
    /// </summary>
    /// <param name="table">The table.</param>
    /// <returns>DataTable.</returns>
    public static DataTable CloneWithName(this DataTable table)
    {
        var dataTable = table.Clone();
        dataTable.TableName = table.TableName;
        return dataTable;
    }

    /// <summary>
    ///     Dumps the row.
    /// </summary>
    /// <param name="dataRow">The data row.</param>
    /// <param name="itemArray">The item array.</param>
    /// <returns>System.String.</returns>
    public static string DumpRow(this DataRow dataRow, object[] itemArray)
    {
        var names = dataRow.Table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        var namesLength = names.Length;
        return string.Join(", ", Enumerable.Range(0, namesLength).Select(i =>
        {
            var name = names[i];
            return $"{name.EncloseInIdentifiers()}:{itemArray[i]}";
        }).ToArray());
    }

    /// <summary>
    ///     Dumps the state of the rows in.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="dataRowState">State of the data row.</param>
    public static void DumpRowsInState(this DataTable dataTable, ILogger logger, DataRowState dataRowState)
    {
        foreach (var dataRow in dataTable.GetRowsInState(dataRowState))
        {
            logger.LogInformation($"Row {dataRowState} => {DumpRow(dataRow, dataRow.ItemArray)}");
        }
    }

    /// <summary>
    ///     Gets the state of the rows in.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="dataRowState">State of the data row.</param>
    /// <returns>IEnumerable&lt;DataRow&gt;.</returns>
    public static IEnumerable<DataRow> GetRowsInState(this DataTable dataTable, DataRowState dataRowState)
    {
        return dataTable.Rows.Cast<DataRow>().Where(r => r.RowState == dataRowState);
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="dataReader">The data reader.</param>
    public static void LoadTable(this DataTable dataTable, IDataReader dataReader)
    {
        dataTable.Load(dataReader);
    }

    /// <summary>
    ///     Loads the table as insert.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="dataReader">The data reader.</param>
    public static void LoadTableAsInsert(this DataTable dataTable, IDataReader dataReader)
    {
        dataReader.ToDataTable();
        MarkRowsAsInserted(dataTable);
    }

    /// <summary>
    ///     Marks the rows as deleted.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    public static void MarkRowsAsDeleted(this DataTable dataTable)
    {
        foreach (DataRow row in dataTable.Rows)
        {
            row.Delete();
        }
    }

    /// <summary>
    ///     Marks the rows as inserted.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    public static void MarkRowsAsInserted(this DataTable dataTable)
    {
        dataTable.AcceptChanges();
        foreach (DataRow row in dataTable.Rows)
        {
            row.SetAdded();
        }
    }

    /// <summary>
    ///     Patches the bool columns.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="columns">The columns.</param>
    public static void PatchBoolColumns(this DataTable dataTable, DataColumnCollection columns)
    {
        foreach (DataColumn column in columns)
        {
            if (column.DataType == typeof(bool))
            {
                var splitCamelCase = column.ColumnName.SplitCamelCase();
                for (var r = 0; r < dataTable.Rows.Count; r++)
                {
                    var found = false;
                    foreach (var value in splitCamelCase ??
#if NET35 || NET40 || NET45
                                          new string[0]
#else
                                          Array.Empty<string>()
#endif
                                          )
                    {
                        if (dataTable.Rows[r][column.ColumnName]?.ToString() == value)
                        {
                            dataTable.Rows[r][column.ColumnName] = true;
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        if (!bool.TryParse(dataTable.Rows[r][column.ColumnName]?.ToString().ToLower(),
                                out var value))
                        {
                            int.TryParse(dataTable.Rows[r][column.ColumnName]?.ToString().ToLower(),
                                out var intValue);
                            value = intValue != 0;
                        }

                        dataTable.Rows[r][column.ColumnName] = value;
                    }
                }
            }
        }
    }

    /// <summary>
    ///     Puts the null on empty value.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    public static void PutNullOnEmptyValue(this DataTable dataTable)
    {
        for (var i = 0; i < dataTable.Columns.Count; i++)
        {
            if (dataTable.Columns[i].DataType == typeof(DateTime) ||
                dataTable.Columns[i].DataType == typeof(string) ||
                dataTable.Columns[i].DataType == typeof(bool) ||
                dataTable.Columns[i].DataType == typeof(short) ||
                dataTable.Columns[i].DataType == typeof(byte) ||
                dataTable.Columns[i].DataType == typeof(int) ||
                dataTable.Columns[i].DataType == typeof(long) ||
                dataTable.Columns[i].DataType == typeof(decimal) ||
                dataTable.Columns[i].DataType == typeof(float) ||
                dataTable.Columns[i].DataType == typeof(double))
            {
                for (var r = 0; r < dataTable.Rows.Count; r++)
                {
                    if (dataTable.Rows[r][i] is string &&
#if NET35
                        string.IsNullOrEmpty((string)dataTable.Rows[r][i])
#else
                        string.IsNullOrWhiteSpace((string)dataTable.Rows[r][i])
#endif
                        )
                    {
                        if (dataTable.Columns[i].AllowDBNull)
                        {
                            dataTable.Rows[r][i] = DBNull.Value;
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    ///     Sets the primary key.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="primaryKey">The primary key.</param>
    public static void SetPrimaryKey(this DataTable dataTable, params string[] primaryKey)
    {
        var dataColumns = new List<DataColumn>();
        foreach (var s in primaryKey)
        {
            var firstOrDefault = dataTable.Columns.Cast<DataColumn>()
                .FirstOrDefault(c => c.ColumnName == s);
            dataColumns.Add(firstOrDefault);
        }

        dataTable.PrimaryKey = dataColumns.ToArray();
    }

    /// <summary>
    ///     Converts to chunks.
    /// </summary>
    /// <param name="originalTable">The original table.</param>
    /// <param name="batchSize">Size of the batch.</param>
    /// <returns>List&lt;DataTable&gt;.</returns>
    public static List<DataTable> ToChunks(this DataTable originalTable, int batchSize)
    {
        var tables = new List<DataTable>();
        var i = 0;
        var j = 1;
        var newDt = originalTable.Clone();
        newDt.TableName = "Table_" + j;
        newDt.Clear();
        foreach (DataRow row in originalTable.Rows)
        {
            var newRow = newDt.NewRow();
            newRow.ItemArray = row.ItemArray;
            newDt.Rows.Add(newRow);
            i++;
            if (i == batchSize)
            {
                tables.Add(newDt);
                j++;
                newDt = originalTable.Clone();
                newDt.TableName = "Table_" + j;
                newDt.Clear();
                i = 0;
            }
        }

        if (newDt.Rows.Count > 0)
        {
            tables.Add(newDt);
            j++;
            newDt = originalTable.Clone();
            newDt.TableName = "Table_" + j;
            newDt.Clear();
        }

        return tables;
    }

    /// <summary>
    ///     Converts to data reader.
    /// </summary>
    /// <param name="table">The table.</param>
    /// <returns>IDataReader.</returns>
    public static IDataReader ToDataReader(this DataTable table)
    {
        return new DataTableReader(table);
    }

    /// <summary>
    ///     Converts to select.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="where">The where.</param>
    /// <returns>System.String.</returns>
    public static string ToSelect(this DataTable dataTable, string where = "0=1")
    {
        var columns = dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName.EncloseInIdentifiers()).ToArray();
        return ToSelect(dataTable, where, columns);
    }

    /// <summary>
    ///     Converts to select.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="where">The where.</param>
    /// <param name="columns">The columns.</param>
    /// <returns>System.String.</returns>
    public static string ToSelect(this DataTable dataTable, string where, string[] columns)
    {
        return SelectCommandUtility.ToSelect(dataTable.TableName, where, columns);
    }

    /// <summary>
    /// Removes the empty columns.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    public static void RemoveEmptyColumns(this DataTable dataTable)
    {
        var filledColumns = new bool[dataTable.Columns.Count];
        for (int r = 0; r < dataTable.Rows.Count; r++)
        {
            for (int c = 0; c < dataTable.Columns.Count; c++)
            {
                if (filledColumns[c])
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(dataTable.Rows[r][c]?.ToString()))
                {
                    filledColumns[c] = true;
                }
            }
        }

        var columnNames = dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        for (var i = 0; i < filledColumns.Length; i++)
        {
            if (!filledColumns[i])
            {
                dataTable.Columns.Remove(columnNames[i]);
            }
        }
    }
}