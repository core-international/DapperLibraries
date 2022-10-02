using System.Data;
using Dapper;
using DapperLibrary.DbContexts;
using DapperLibrary.Statements;

namespace DapperLibrary.Extensions.Data;

/// <summary>
/// LoadExtension class.
/// </summary>
public static class LoadExtensionDefaultConnection
{
    /// <summary>
    ///     Filters the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext dapperContext,
        DataTable dataTable, string where)
    {
        return dapperContext.LoadTableWithConnection( dapperContext.ConnectionStringToRead, dataTable, where);
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context, string tableName)
    {
        return context.LoadTableWithConnection(context.ConnectionStringToRead, tableName, false, "1=1");
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> [as inserted].</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context, string tableName,
        bool asInserted)
    {
        return context.LoadTableWithConnection(context.ConnectionStringToRead, tableName, asInserted, "1=1");
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context, string tableName,
        string where)
    {
        return context.LoadTableWithConnection(context.ConnectionStringToRead, tableName, false, where);
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> table rows are loaded as inserted.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context,
        string tableName,
        bool asInserted, string where)
    {
        return context.LoadTableWithConnection( context.ConnectionStringToRead,
            tableName,asInserted, where);
    }

    /// <summary>
    ///     Loads the table as inserted.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableAsInserted(this DapperContext context,
        string tableName, string where = "1=1")
    {
        return context.LoadTableWithConnection(context.ConnectionStringToRead, tableName, true, where);
    }

    /// <summary>
    ///     Loads the table from select.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="select">The select.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableFromSelect(this DapperContext context, string select,
        params object[] values)
    {
        return context.LoadTableFromSelectWithConnection(context.ConnectionStringToRead,  select, values);
    }
}