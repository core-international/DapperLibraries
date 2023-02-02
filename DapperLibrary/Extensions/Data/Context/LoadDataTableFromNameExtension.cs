using System.Data;
using System.Threading.Tasks;
#if NET5_0_OR_GREATER
using Dapper;
#endif
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class LoadDataTableFromNameExtension
{
    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> [as inserted].</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadDataTableFromNameWithConnection(this DapperContext context, string connectionStringName,
        string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        return context.Run(() =>LoadDataTableFromNameWithConnectionAsync(context, connectionStringName, tableName, asInserted, where)).Result;
    }

    /// <summary>
    ///     Loads the data table from name with connection.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadDataTableFromNameWithConnection(this DapperContext context, string connectionStringName,
        string tableName,
        string where = "1=1", params object[] values)
    {
        return context.Run(() => LoadDataTableFromNameWithConnectionAsync(context, connectionStringName, tableName, false, where)).Result;
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> table rows are loaded as inserted.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> LoadDataTableFromNameWithConnectionAsync(this DapperContext context,
        string connectionStringName, string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        var dbConnection = context.CreateConnection(connectionStringName);
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);

        var tableColumnsFromDb = SelectCommandUtility.ToSelect(context.DatabaseModel, tableName, where, values);
        using var reader = await dbConnection.ExecuteReaderAsync(tableColumnsFromDb);
        var dataTable = new DataTable(tableName);
        if (asInserted)
        {
            dataTable.LoadTableAsInsert(reader);
        }
        else
        {
            dataTable.Load(reader);
        }

        return dataTable;
    }

    /// <summary>
    ///     Loads the data table from name with connection asynchronous.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>Task&lt;DataTable&gt;.</returns>
    public static Task<DataTable> LoadDataTableFromNameWithConnectionAsync(this DapperContext context,
        string connectionStringName, string tableName,
        string where = "1=1", params object[] values)
    {
        return LoadDataTableFromNameWithConnectionAsync(context, connectionStringName, tableName,
            false, where, values);
    }
}