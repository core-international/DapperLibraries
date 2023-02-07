using System;
using System.Data;

namespace DapperLibrary.Extensions.Data.Manipulation
{
    /// <summary>
    /// DataColumnExtender class.
    /// </summary>
    public static class DataColumnExtender
    {
        /// <summary>
        /// Gets the type for.
        /// </summary>
        /// <param name="column">The column.</param>
        /// <param name="mappedColumnType">Type of the mapped column.</param>
        /// <param name="textType">Type of the text.</param>
        /// <returns></returns>
        /// <exception cref="System.NotSupportedException">No type mapping is provided for {column.DataType.Name}</exception>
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
}