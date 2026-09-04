using System;
using System.Data;

namespace DapperLibrary;

internal static class DataRowUtilityExtension
{
    public static string ToString(this DataRow? dataRow, string columnName)
    {
        if (dataRow != null)
        {
            return dataRow[columnName].ToString();
        }

        return string.Empty;
    }

    extension(DataRow dataRow)
    {
        public bool IsNullOrEmpty(string columnName)
        {
            return dataRow[columnName].IsNullOrEmpty();
        }

        public bool StartsWith(string columnName, string stringToSearch)
        {
            return dataRow[columnName].ToString().StartsWith(stringToSearch);
        }
    }
}