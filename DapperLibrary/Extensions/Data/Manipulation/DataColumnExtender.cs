using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Model;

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

        /// <summary>
        /// Makes the list.
        /// </summary>
        /// <param name="columns">The columns.</param>
        /// <param name="maxColumnLength">The maximum column length.</param>
        /// <param name="databaseModel"></param>
        /// <param name="makeSafe">The make safe.</param>
        /// <returns></returns>
        /// <exception cref="System.ArgumentException">Invalid column list! - columns</exception>
        public static string MakeList(this DataColumn[] columns, int maxColumnLength, DatabaseModel databaseModel, Func<string, int, string>? makeSafe = null)
        {
            if (columns == null || columns.Length < 1)
            {
                throw new ArgumentException("Invalid column list!", nameof(columns));
            }

            var stringBuilder = new StringBuilder();
            var isFirst = true;
            var dataColumnArray = columns;
            foreach (var dataColumn in dataColumnArray)
            {
                if (!isFirst)
                {
                    stringBuilder.Append(", ");
                }

                stringBuilder.Append((makeSafe ?? ((inputValue, length) => inputValue.MakeSafe(databaseModel,length, true)))(dataColumn.ColumnName, maxColumnLength));
                isFirst = false;
            }

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Makes the list.
        /// </summary>
        /// <param name="columns">The columns.</param>
        /// <param name="mappedColumnType">Type of the mapped column.</param>
        /// <param name="maxColumnLength">The maximum column length.</param>
        /// <param name="textType">Type of the text.</param>
        /// <param name="databaseModel"></param>
        /// <param name="getTypeFor">The get type for.</param>
        /// <param name="makeSafe">The make safe.</param>
        /// <returns></returns>
        /// <exception cref="System.ArgumentException">Invalid column list! - columns</exception>
        public static string MakeList(this DataColumnCollection columns, Func<string, string> mappedColumnType,
            int maxColumnLength, string textType, DatabaseModel databaseModel, Func<DataColumn, string>? getTypeFor = null,
            Func<string, int, string>? makeSafe = null)
        {
            return MakeList(columns, mappedColumnType, maxColumnLength, textType, databaseModel, out _, getTypeFor, makeSafe);
        }

        /// <summary>
        /// Makes the list.
        /// </summary>
        /// <param name="columns">The columns.</param>
        /// <param name="mappedColumnType">Type of the mapped column.</param>
        /// <param name="maxColumnLength">The maximum column length.</param>
        /// <param name="textType">Type of the text.</param>
        /// <param name="databaseModel"></param>
        /// <param name="columnDefinitions">The column definitions.</param>
        /// <param name="getTypeFor">The get type for.</param>
        /// <param name="makeSafe">The make safe.</param>
        /// <returns></returns>
        /// <exception cref="System.ArgumentException">Invalid column list! - columns</exception>
        public static string MakeList(this DataColumnCollection columns, Func<string, string> mappedColumnType,
            int maxColumnLength, string textType, DatabaseModel databaseModel, out string[] columnDefinitions,
            Func<DataColumn, string>? getTypeFor = null,
            Func<string, int, string>? makeSafe = null)
        {
            if (columns == null || columns.Count < 1)
            {
                throw new ArgumentException("Invalid column list!", nameof(columns));
            }

            var definitions = new List<string>();
            var stringBuilder = new StringBuilder();
            var isFirst = true;
            foreach (DataColumn column in columns)
            {
                if (!isFirst)
                {
                    stringBuilder.Append(", ");
                }

                var str = (makeSafe ?? ((inputValue, length) => inputValue.MakeSafe(databaseModel, length, true)))(column.ColumnName, maxColumnLength);
                var typeFor = (getTypeFor ?? (c => GetTypeFor(c, mappedColumnType.Invoke(c.ColumnName), textType))).Invoke(column);
                var format = $"{str} {typeFor}";
                definitions.Add(format);
                stringBuilder.Append(format);
                isFirst = false;
            }

            columnDefinitions = definitions.ToArray();
            return stringBuilder.ToString();
        }
    }
}