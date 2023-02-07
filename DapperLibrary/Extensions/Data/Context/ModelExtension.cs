using System;
using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Manipulation;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Extensions.Data.Context
{
    public static class DapperExtension
    {
        /// <summary>
        /// Removes the identifiers.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public static string RemoveIdentifiers(this DapperContext context, string? value)
        {
            return context.DatabaseModel.RemoveIdentifiers(value);
        }

        /// <summary>
        /// Makes the list.
        /// </summary>
        /// <param name="context">The context database context.</param>
        /// <param name="columns">The columns.</param>
        /// <param name="maxColumnLength">The maximum column length.</param>
        /// <param name="makeSafe">The make safe.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">Invalid column list! - columns</exception>
        public static string MakeList(this DapperContext context, DataColumn[] columns, int maxColumnLength,
            Func<string, int, string>? makeSafe = null)
        {
            return context.DatabaseModel.MakeList(columns, maxColumnLength, makeSafe);
        }

        /// <summary>
        /// Makes the list.
        /// </summary>
        /// <param name="context">The context database context.</param>
        /// <param name="columns">The columns.</param>
        /// <param name="mappedColumnType">Type of the mapped column.</param>
        /// <param name="maxColumnLength">The maximum column length.</param>
        /// <param name="textType">Type of the text.</param>
        /// <param name="getTypeFor">The get type for.</param>
        /// <param name="makeSafe">The make safe.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">Invalid column list! - columns</exception>
        public static string MakeList(this DapperContext context, DataColumnCollection columns,
            Func<string, string> mappedColumnType,
            int maxColumnLength, string textType, Func<DataColumn, string>? getTypeFor = null,
            Func<string, int, string>? makeSafe = null)
        {
            return context.DatabaseModel.MakeList(columns, mappedColumnType, maxColumnLength, textType, out _, getTypeFor, makeSafe);
        }

        /// <summary>
        /// Makes the list.
        /// </summary>
        /// <param name="context">The context database context.</param>
        /// <param name="columns">The columns.</param>
        /// <param name="mappedColumnType">Type of the mapped column.</param>
        /// <param name="maxColumnLength">The maximum column length.</param>
        /// <param name="textType">Type of the text.</param>
        /// <param name="columnDefinitions">The column definitions.</param>
        /// <param name="getTypeFor">The get type for.</param>
        /// <param name="makeSafe">The make safe.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">Invalid column list! - columns</exception>
        public static string MakeList(this DapperContext context, DataColumnCollection columns,
            Func<string, string> mappedColumnType,
            int maxColumnLength, string textType, out string[] columnDefinitions,
            Func<DataColumn, string>? getTypeFor = null,
            Func<string, int, string>? makeSafe = null)
        {
            return context.DatabaseModel.MakeList(columns, mappedColumnType, maxColumnLength, textType, out columnDefinitions, getTypeFor, makeSafe);
        }

        /// <summary>
        ///     Inspects a DataTable and return a SQL string that can be used to CREATE a TABLE in SQL Server.
        /// </summary>
        /// <param name="context">The context database context.</param>
        /// <param name="table">The table.</param>
        /// <param name="primaryKeySize">Size of the primary key.</param>
        /// <param name="logger">The logger.</param>
        /// <returns></returns>
        public static string GetCreateTableSql(this DapperContext context, DataTable table, int primaryKeySize,
            ILogger? logger = null)
        {
            return context.DatabaseModel.GetCreateTableSql(table, primaryKeySize, logger);
        }

        /// <summary>
        /// Dumps the state of the rows in.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="dataTable">The data table.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="dataRowState">State of the data row.</param>
        public static void DumpRowsInState(this DapperContext context, DataTable dataTable, ILogger? logger,
            DataRowState dataRowState)
        {
            context.DatabaseModel.DumpRowsInState(dataTable, logger, dataRowState);
        }

        /// <summary>
        /// Encloses the in identifiers.
        /// </summary>
        /// <param name="context">The context database context.</param>
        /// <param name="name">The name.</param>
        /// <returns></returns>
        public static string EncloseInIdentifiers(this DapperContext context, string? name)
        {
            return context.DatabaseModel.EncloseInIdentifiers(name);
        }

        /// <summary>
        /// Makes the safe.
        /// </summary>
        /// <param name="context">The context database context.</param>
        /// <param name="inputValue">The input value.</param>
        /// <param name="maxColumnLength">The maximum column length.</param>
        /// <param name="firstLetterUppercase"></param>
        /// <returns></returns>
        public static string MakeSafe(this DapperContext context, string? inputValue, int maxColumnLength,
            bool firstLetterUppercase)
        {
            return context.DatabaseModel.MakeSafe(inputValue, maxColumnLength, firstLetterUppercase);
        }


    }
}
