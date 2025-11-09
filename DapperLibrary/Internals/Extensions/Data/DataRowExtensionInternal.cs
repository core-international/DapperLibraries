using System;
using System.Data;

namespace DapperLibrary;

internal static class DataRowExtensionInternal
{
    extension(DataRow row)
    {
        public object[] GetOriginalItemArray()
        {
            var item = new Object[row.Table.Columns.Count];
            for (var i = 0; i < item.Length; i++)
            {
                item[i] = row[i, DataRowVersion.Original];
            }
            return item;
        }

        public object?[] GetRowValues(string[] columnNames)
        {
            return row.GetRowValues(columnNames, new Object[columnNames.Length]);
        }

        internal object?[] GetRowValues(string[] columnNames, object?[] values)
        {
            for (var i = 0; i < columnNames.Length; i++)
            {
                var str = columnNames[i];
                values[i] = row[str] == DBNull.Value ? null : row[str];
            }
            return values;
        }

        public object? GetValue(string columnName)
        {
            if (!row.Table.Columns.Contains(columnName))
            {
                return null;
            }

            if (row[columnName] == DBNull.Value)
            {
                return null;
            }

            return row[columnName];
        }

        public T? GetValue<T>(string columnName)
        {
            return GetValue(row, columnName).ConvertTo<T>();
        }

        public object? GetValue(int index)
        {
            if (row.Table.Columns.Count <= index)
            {
                return null;
            }
            if (row[index] == DBNull.Value)
            {
                return null;
            }
            return row[index];
        }

        public T? GetValue<T>(int index)
        {
            return row.GetValue(index).ConvertTo<T>();
        }

        public bool RowsAreEqual(DataRow otherRow)
        {
            if (row == null || otherRow == null)
            {
                return false;
            }
            if (row.Table.Columns.Count != otherRow.Table.Columns.Count)
            {
                return false;
            }
            var enumerator = row.Table.Columns.GetEnumerator();
            try
            {
                while (enumerator.MoveNext())
                {
                    var current = (DataColumn?)enumerator.Current!;
                    var item = row[current];
                    var obj = otherRow.Table.Columns.Contains(current.ColumnName) ? otherRow[current.ColumnName] : null;
                    if (item == DBNull.Value && obj == DBNull.Value)
                    {
                        continue;
                    }

                    bool flag;
                    if (item == DBNull.Value || obj == DBNull.Value)
                    {
                        flag = false;
                        return flag;
                    }
                    else
                    {
                        if (Equals(item, obj))
                        {
                            continue;
                        }
                        flag = false;
                        return flag;
                    }
                }
                return true;
            }
            finally
            {
                var disposable = enumerator as IDisposable;
                disposable?.Dispose();
            }
        }

        public bool SetValue(string columnName, object? value)
        {
            if (!row.Table.Columns.Contains(columnName))
            {
                return false;
            }
            row[columnName] = value == DBNull.Value ? null : value;
            return true;
        }

        public bool SetValue(int index, object? value)
        {
            if (row.Table.Columns.Count <= index)
            {
                return false;
            }
            row[index] = value == DBNull.Value ? null : value;
            return true;
        }
    }
}