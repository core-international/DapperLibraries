using System;
using System.Data;

namespace DapperLibrary;

internal static class DataRowExtension
{
    public static string ToString(this DataRow? dataRow, string columnName)
    {
        if (dataRow != null)
        {
            return dataRow[columnName].ToString();
        }

        return string.Empty;
    }

    public static bool IsNullOrEmpty(this DataRow dataRow, string columnName)
    {
        return dataRow[columnName].IsNullOrEmpty();
    }

    public static bool StartsWith(this DataRow dataRow, string columnName, string stringToSearch)
    {
        return dataRow[columnName].ToString().StartsWith(stringToSearch);
    }
}