using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class LoadDataTableFromNameExtension
{
    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> table rows are loaded as inserted.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadDataTableFromName(this DapperContext context,
        string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        return LoadDataTableFromNameWithConnection(context, context.ConnectionStringToRead,
            tableName, asInserted, where, values);
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadDataTableFromName(this DapperContext context, string tableName,
        string where = "1=1", params object[] values)
    {
        return LoadDataTableFromNameWithConnection(context, context.ConnectionStringToRead, tableName, false, where,
            values);
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> table rows are loaded as inserted.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static Task<DataTable> LoadDataTableFromNameAsync(this DapperContext context,
        string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        return LoadDataTableFromNameWithConnectionAsync(context, context.ConnectionStringToRead,
            tableName, asInserted, where, values);
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> LoadDataTableFromNameAsync(this DapperContext context, string tableName,
        string where = "1=1", params object[] values)
    {
        return await LoadDataTableFromNameWithConnectionAsync(context, context.ConnectionStringToRead, tableName, false,
            where,
            values);
    }
}