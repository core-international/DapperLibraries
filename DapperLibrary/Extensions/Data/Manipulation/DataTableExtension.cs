using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Statements;
using DapperLibrary.Tables;

namespace DapperLibrary.Data.Manipulation;

public static class DataTableExtension
{
    public static DataSet ToDataSet(this DataTable table)
    {
        var dataSet = new DataSet();
        if (table.DataSet != null)
        {
            table.DataSet.Tables.Remove(table);
        }
        dataSet.Tables.Add(table);
        return dataSet;
    }

    public static DataTable CopyToDataTable(this IEnumerable<DataRow> sortedRows, string tableName)
    {
        var copyToDataTable = sortedRows.CopyToDataTable();
        copyToDataTable.TableName = tableName;
        if (string.IsNullOrEmpty(copyToDataTable.TableName))
        {
            copyToDataTable.TableName = "DataTable";
        }
        return copyToDataTable;
    }

    public static DataTable Sort(this DataTable table, params (string ColumnName, SortDirection Direction)[] columnsToSort)
    {
        if (columnsToSort.Length == 0)
        {
            return table;
        }
        OrderedEnumerableRowCollection<DataRow> rows;
        var valueTuple = columnsToSort.First();
        rows = valueTuple.Direction == SortDirection.Ascending ? table.AsEnumerable()
            .OrderBy(row => row[valueTuple.ColumnName]) : table.AsEnumerable()
            .OrderByDescending(row => row[valueTuple.ColumnName]);
        var sortedRows = rows;
        foreach (var source in columnsToSort.Skip(1))
        {

            sortedRows = source.Direction == SortDirection.Ascending ? rows
                .ThenBy(row => row[source.ColumnName]) : rows
                .ThenByDescending(row => row[source.ColumnName]);
        }

        return CopyToDataTable(sortedRows, table.TableName);
    }

    public static DataTable Sort(this DataTable table, params string[] columnsToSort)
    {
        if (columnsToSort.Length == 0)
        {
            return table;
        }
        var rows = table.AsEnumerable()
            .OrderBy(row => row[columnsToSort.First()]);
        var sortedRows = rows;
        foreach (var source in columnsToSort.Skip(1))
        {
            sortedRows = rows
                .ThenBy(row => row[source]);
        }

        return CopyToDataTable(sortedRows, table.TableName);
    }

    public static DataTable SortDescending(this DataTable table, params string[] columnsToSort)
    {
        if (columnsToSort.Length == 0)
        {
            return table;
        }
        var rows = table.AsEnumerable()
            .OrderByDescending(row => row[columnsToSort.First()]);
        var sortedRows = rows;
        foreach (var source in columnsToSort.Skip(1))
        {
            sortedRows = rows
                .ThenByDescending(row => row[source]);
        }

        return CopyToDataTable(sortedRows, table.TableName);
    }

    public static void RemoveRowsByDuplicateColumnValues(this DataTable dataTable, params string[] columnNames)
    {
        var enumerableRowCollection = dataTable.AsEnumerable()
            .Where(i => i.RowState != DataRowState.Deleted).ToArray();
        for (int i = 0; i < enumerableRowCollection.Length; i++)
        {
            for (int j = i + 1; j < enumerableRowCollection.Length; j++)
            {
                var firstRow = columnNames.Select(p => dataTable.Rows[i][p].ToString()).ToArray();
                var otherRow = columnNames.Select(p => dataTable.Rows[j][p].ToString()).ToArray();
                var equal = true;
                for (int c = 0; c < columnNames.Length; c++)
                {
                    if (firstRow[c] != otherRow[c])
                    {
                        equal = false;
                        break;
                    }
                }

                if (equal)
                {
                    dataTable.Rows.RemoveAt(i);
                    i--;
                    enumerableRowCollection = dataTable.AsEnumerable()
                        .Where(ii => ii.RowState != DataRowState.Deleted).ToArray();
                    break;
                }
            }
        }
    }

    public static DataTable? CloneWithName(this DataTable? table)
    {
        var dataTable = table.Clone();
        dataTable.TableName = table.TableName;
        return dataTable;
    }

    public static IEnumerable<DataRow> GetRowsInState(this DataTable? dataTable, DataRowState dataRowState)
    {
        return dataTable.Rows.Cast<DataRow>().Where(r => r.RowState == dataRowState);
    }

    public static void LoadTableAsInsert(this DataTable? dataTable, IDataReader dataReader)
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

    public static void MarkRowsAsInserted(this DataTable? dataTable)
    {
        dataTable.AcceptChanges();
        foreach (DataRow row in dataTable.Rows)
        {
            row.SetAdded();
        }
    }

    public static void PatchBoolColumns(this DataTable? dataTable, DataColumnCollection columns)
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

    public static void PutNullOnEmptyValue(this DataTable? dataTable)
    {
        for (var c = 0; c < dataTable.Columns.Count; c++)
        {
            if (dataTable.Columns[c].DataType == typeof(DateTime) ||
                dataTable.Columns[c].DataType == typeof(string) ||
                dataTable.Columns[c].DataType == typeof(bool) ||
                dataTable.Columns[c].DataType == typeof(short) ||
                dataTable.Columns[c].DataType == typeof(byte) ||
                dataTable.Columns[c].DataType == typeof(int) ||
                dataTable.Columns[c].DataType == typeof(long) ||
                dataTable.Columns[c].DataType == typeof(decimal) ||
                dataTable.Columns[c].DataType == typeof(float) ||
                dataTable.Columns[c].DataType == typeof(double))
            {
                for (var r = 0; r < dataTable.Rows.Count; r++)
                {
                    if (dataTable.Rows[r].RowState != DataRowState.Deleted && dataTable.Rows[r][c] is string && ((string)dataTable.Rows[r][c]).IsNullOrWhiteSpace())
                    {
                        if (dataTable.Columns[c].AllowDBNull)
                        {
                            dataTable.Rows[r][c] = DBNull.Value;
                        }
                    }
                }
            }
        }
    }

    public static void RemoveEmptyColumns(this DataTable? dataTable)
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

    public static void SetPrimaryKey(this DataTable? dataTable, params string[] primaryKey)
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

    public static IDataReader ToDataReader(this DataTable? table)
    {
        return new DataTableReader(table);
    }

    public static string ToSelect(this DataTable? dataTable, DatabaseModel databaseModel, string where = "0=1", params object?[] values)
    {
        var columns = dataTable.Columns.Cast<DataColumn>().Select(c => databaseModel.EncloseInIdentifiers(c.ColumnName)).ToArray();
        return SelectCommandUtility.ToSelect(databaseModel, dataTable.TableName, where, values, columns);
    }
}