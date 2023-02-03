using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Model;
using DapperLibrary.Model.Tables;
using Microsoft.Extensions.Logging;
namespace DapperLibrary.Extensions.Data.Manipulation;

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
    /// <param name="databaseModel"></param>
    /// <param name="itemArray">The item array.</param>
    /// <returns>System.String.</returns>
    public static string DumpRow(this DataRow dataRow, DatabaseModel databaseModel, object[] itemArray)
    {
        var names = dataRow.Table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        var namesLength = names.Length;
        return string.Join(", ", Enumerable.Range(0, namesLength).Select(i =>
        {
            var name = names[i];
            return $"{databaseModel.EncloseInIdentifiers(name)}:{itemArray[i]}";
        }).ToArray());
    }

    /// <summary>
    ///     Dumps the state of the rows in.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="dataRowState">State of the data row.</param>
    public static void DumpRowsInState(this DataTable dataTable, DatabaseModel databaseModel, ILogger? logger, DataRowState dataRowState)
    {
        foreach (var dataRow in dataTable.GetRowsInState(dataRowState))
        {
            logger?.LogInformation($"Row {dataRowState} => {dataRow.DumpRow(databaseModel, dataRow.ItemArray)}");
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
    ///     Loads the table as insert.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="dataReader">The data reader.</param>
    public static void LoadTableAsInsert(this DataTable dataTable, IDataReader dataReader)
    {
        dataTable.Load(dataReader);
        dataTable.MarkRowsAsInserted();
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
    ///     Removes the empty columns.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    public static void RemoveEmptyColumns(this DataTable dataTable)
    {
        var filledColumns = new bool[dataTable.Columns.Count];
        for (var r = 0; r < dataTable.Rows.Count; r++)
        {
            for (var c = 0; c < dataTable.Columns.Count; c++)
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

}