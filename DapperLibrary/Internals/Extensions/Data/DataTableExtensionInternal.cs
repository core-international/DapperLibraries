using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Model;
using DapperLibrary.Tables;

namespace DapperLibrary;

internal static class DataTableExtensionInternal
{
    extension(DataTable table)
    {
        public DataTable Sort(params (string ColumnName, SortDirection Direction)[] columnsToSort)
        {
            if (columnsToSort.Length == 0)
            {
                return table;
            }

            var valueTuple = columnsToSort.First();
            OrderedEnumerableRowCollection<DataRow> rows = valueTuple.Direction == SortDirection.Ascending ? 
                table.AsEnumerable()
                .OrderBy(row => row[valueTuple.ColumnName]) : table.AsEnumerable()
                .OrderByDescending(row => row[valueTuple.ColumnName]);
            var sortedRows = rows;
            foreach (var source in columnsToSort.Skip(1))
            {

                sortedRows = source.Direction == SortDirection.Ascending ? rows
                    .ThenBy(row => row[source.ColumnName]) : rows
                    .ThenByDescending(row => row[source.ColumnName]);
            }

            return sortedRows.CopyToDataTable(table.TableName);
        }

        public DataTable Sort(params string[] columnsToSort)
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

            return sortedRows.CopyToDataTable(table.TableName);
        }

        public DataTable SortDescending(params string[] columnsToSort)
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

            return sortedRows.CopyToDataTable(table.TableName);
        }

        public void RemoveRowsByDuplicateColumnValues(params string[] columnNames)
        {
            var enumerableRowCollection = table.AsEnumerable()
                .Where(i => i.RowState != DataRowState.Deleted).ToArray();
            for (var i = 0; i < enumerableRowCollection.Length; i++)
            {
                for (var j = i + 1; j < enumerableRowCollection.Length; j++)
                {
                    var firstRow = columnNames.Select(p => table.Rows[i][p].ToString()).ToArray();
                    var otherRow = columnNames.Select(p => table.Rows[j][p].ToString()).ToArray();
                    var equal = true;
                    for (var c = 0; c < columnNames.Length; c++)
                    {
                        if (firstRow[c] != otherRow[c])
                        {
                            equal = false;
                            break;
                        }
                    }

                    if (equal)
                    {
                        table.Rows.RemoveAt(i);
                        i--;
                        enumerableRowCollection = table.AsEnumerable()
                            .Where(ii => ii.RowState != DataRowState.Deleted).ToArray();
                        break;
                    }
                }
            }
        }

        public DataTable CloneWithName()
        {
            var dataTable = table.Clone();
            dataTable.TableName = table.TableName;
            return dataTable;
        }

        public IEnumerable<DataRow> GetRowsInState(DataRowState dataRowState)
        {
            return table.Rows.Cast<DataRow>().Where(r => r.RowState == dataRowState);
        }

        public void LoadTableAsInsert(IDataReader dataReader)
        {
            table.Load(dataReader);
            table.MarkRowsAsInserted();
        }

        public void MarkRowsAsDeleted()
        {
            foreach (DataRow row in table.Rows)
            {
                row.Delete();
            }
        }

        public void MarkRowsAsInserted()
        {
            table.AcceptChanges();
            foreach (DataRow row in table.Rows)
            {
                row.SetAdded();
            }
        }

        public void PatchBoolColumns(DataColumnCollection columns)
        {
            foreach (DataColumn column in columns)
            {
                if (column.DataType == typeof(bool))
                {
                    var splitCamelCase = column.ColumnName.SplitCamelCase();
                    for (var r = 0; r < table.Rows.Count; r++)
                    {
                        var found = false;
                        foreach (var value in splitCamelCase ?? default(string).EmptyArray())
                        {
                            if (table.Rows[r][column.ColumnName]?.ToString() == value)
                            {
                                table.Rows[r][column.ColumnName] = true;
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                        {
                            if (!bool.TryParse(table.Rows[r][column.ColumnName]?.ToString().ToLower(),
                                    out var value))
                            {
                                int.TryParse(table.Rows[r][column.ColumnName]?.ToString().ToLower(),
                                    out var intValue);
                                value = intValue != 0;
                            }

                            table.Rows[r][column.ColumnName] = value;
                        }
                    }
                }
            }
        }

        public void PutNullOnEmptyValue()
        {
            for (var c = 0; c < table.Columns.Count; c++)
            {
                if (table.Columns[c].DataType == typeof(DateTime) ||
                    table.Columns[c].DataType == typeof(string) ||
                    table.Columns[c].DataType == typeof(bool) ||
                    table.Columns[c].DataType == typeof(short) ||
                    table.Columns[c].DataType == typeof(byte) ||
                    table.Columns[c].DataType == typeof(int) ||
                    table.Columns[c].DataType == typeof(long) ||
                    table.Columns[c].DataType == typeof(decimal) ||
                    table.Columns[c].DataType == typeof(float) ||
                    table.Columns[c].DataType == typeof(double))
                {
                    for (var r = 0; r < table.Rows.Count; r++)
                    {
                        if (table.Rows[r].RowState != DataRowState.Deleted && table.Rows[r][c] is string && 
                            ((string)table.Rows[r][c]).IsNullOrWhiteSpace())
                        {
                            if (table.Columns[c].AllowDBNull)
                            {
                                table.Rows[r][c] = DBNull.Value;
                            }
                        }
                    }
                }
            }
        }

        public void RemoveEmptyColumns()
        {
            var filledColumns = new bool[table.Columns.Count];
            for (var r = 0; r < table.Rows.Count; r++)
            {
                for (var c = 0; c < table.Columns.Count; c++)
                {
                    if (filledColumns[c])
                    {
                        continue;
                    }

                    if (!string.IsNullOrEmpty(table.Rows[r][c]?.ToString()))
                    {
                        filledColumns[c] = true;
                    }
                }
            }

            var columnNames = table.Columns.Cast<DataColumn>().Select(c => 
                c.ColumnName).ToArray();
            for (var i = 0; i < filledColumns.Length; i++)
            {
                if (!filledColumns[i])
                {
                    table.Columns.Remove(columnNames[i]);
                }
            }
        }

        public void SetPrimaryKey(params string[] primaryKey)
        {
            var dataColumns = new List<DataColumn>();
            foreach (var s in primaryKey)
            {
                var firstOrDefault = table.Columns.Cast<DataColumn>()
                    .FirstOrDefault(c => c.ColumnName == s);
                dataColumns.Add(firstOrDefault);
            }

            table.PrimaryKey = dataColumns.ToArray();
        }

        public IDataReader ToDataReader()
        {
            return new DataTableReader(table);
        }

        public string ToSelect(IDatabaseModel databaseModel, string where = "0=1", params object?[] values)
        {
            var columns = table.Columns.Cast<DataColumn>().Select(c => 
                databaseModel.EncloseInIdentifiers(c.ColumnName)).ToArray();
            return databaseModel.ToSelect(table.TableName, where, values, columns);
        }

        public DataSet ToDataSet()
        {
            var dataSet = new DataSet();
            table.DataSet?.Tables.Remove(table);
            dataSet.Tables.Add(table);
            return dataSet;
        }
    }
}