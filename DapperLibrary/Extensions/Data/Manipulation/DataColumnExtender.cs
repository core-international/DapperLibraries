using System;
using System.Data;

namespace DapperLibrary.Extensions.Data.Manipulation;

public static class DataColumnExtender
{
    public static string GetTypeFor(this DataColumn column, string mappedColumnType, string textType)
    {
        if (column.DataType == typeof(string) && column.MaxLength < 0)
        {
            mappedColumnType = textType;
        }

        if (mappedColumnType == null)
        {
            throw new NotSupportedException($"No type mapping is provided for {column.DataType.Name}");
        }

        return string.Format(mappedColumnType, column.MaxLength, column.AllowDBNull ? string.Empty : "NOT ");
    }
}