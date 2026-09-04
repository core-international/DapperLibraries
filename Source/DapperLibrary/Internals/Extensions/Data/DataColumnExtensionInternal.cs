using System;
using System.Data;

namespace DapperLibrary;

internal static class DataColumnExtensionInternal
{
    extension(DataColumn column)
    {
        public string GetTypeFor(string mappedColumnType, string textType)
        {
            if (column.DataType == typeof(string) && column.MaxLength < 0)
            {
                mappedColumnType = textType;
            }

            if (mappedColumnType == null)
            {
                throw new NotSupportedException($"No type mapping is provided for {column.DataType.Name}");
            }

            return string.Format(mappedColumnType, column.MaxLength, column.AllowDBNull ? string.Empty : 
                "NOT ");
        }
    }
}