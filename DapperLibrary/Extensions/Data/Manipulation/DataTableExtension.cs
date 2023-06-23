using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace DapperLibrary.Extensions.Data.Manipulation;

public static class DataTableExtension
{
    public static DataTable CloneWithName(this DataTable table)
    {
        var dataTable = table.Clone();
        dataTable.TableName = table.TableName;
        return dataTable;
    }

    public static IEnumerable<DataRow> GetRowsInState(this DataTable dataTable, DataRowState dataRowState)
    {
        return dataTable.Rows.Cast<DataRow>().Where(r => r.RowState == dataRowState);
    }

    public static void LoadTableAsInsert(this DataTable dataTable, IDataReader dataReader)
    {
        dataTable.Load(dataReader);
        dataTable.MarkRowsAsInserted();
    }

    public static void MarkRowsAsDeleted(this DataTable dataTable)
    {
        foreach (DataRow row in dataTable.Rows)
        {
            row.Delete();
        }
    }

    public static void MarkRowsAsInserted(this DataTable dataTable)
    {
        dataTable.AcceptChanges();
        foreach (DataRow row in dataTable.Rows)
        {
            row.SetAdded();
        }
    }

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
                    foreach (var value in splitCamelCase ?? default(string).EmptyArray())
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
                    if (dataTable.Rows[r][i] is string && ((string)dataTable.Rows[r][i]).IsNullOrWhiteSpace()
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