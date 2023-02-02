using System;
using System.Data;

namespace DapperLibrary.Extensions.BaseTypes
{
    public static class DataRowExtension
    {
        public static object? GetValue(this DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) ? (row[columnName] == DBNull.Value ? null : row[columnName]) : null;
        }

        public static object? GetValue(this DataRow row, int index)
        {
            return row.Table.Columns.Count<index ? (row[index] == DBNull.Value ? null : row[index]) : null;
        }

        public static bool SetValue(this DataRow row, string columnName, object? value)
        {
            if(row.Table.Columns.Contains(columnName))
            {
                row[columnName] = (value==DBNull.Value ? null : value);
                return true;
            }

            return false;
        }

        public static bool SetValue(this DataRow row, int index, object? value)
        {
            if (row.Table.Columns.Count < index)
            {
                row[index] = value == DBNull.Value ? null : value;
                return true;
            }

            return false;
        }

    }
}
