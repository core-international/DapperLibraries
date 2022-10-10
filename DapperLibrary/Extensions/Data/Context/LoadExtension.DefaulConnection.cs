using System.Data;
using System.Threading.Tasks;
using Dapper;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Statements;

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
///     LoadExtension class.
/// </summary>
public static partial class LoadExtension

{
    /// <summary>
    ///     Filters the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> LoadDataTableAsync(this DapperContext dapperContext,
        DataTable dataTable, string where = "1=1", params object[] values)
    {
        using var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        await dbConnection.OpenAsync();
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.CommandText = dataTable.ToSelect(where, values);
        var reader = await dbCommand.ExecuteReaderAsync();
        var table = reader.ToDataTable();
        table.TableName = dataTable.TableName;
        return table;
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTable(this DapperContext context, string tableName,
        string where = "1=1", params object[] values)
    {
        return context.LoadTableWithConnection(context.ConnectionStringToRead, tableName, false, where, values);
    }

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
    public static DataTable LoadTable(this DapperContext context, string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        return context.LoadTableWithConnectionAsync(context.ConnectionStringToRead, tableName, asInserted, where)
            .Result;
    }

    /// <summary>
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> LoadTableAsync(this DapperContext context, string tableName,
        string where = "1=1", params object[] values)
    {
        return await context.LoadTableWithConnectionAsync(context.ConnectionStringToRead, tableName, false, where,
            values);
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
    public static async Task<DataTable> LoadTableAsync(this DapperContext context, string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        using var dbConnection = context.CreateConnection(context.ConnectionStringToRead);
        await dbConnection.OpenAsync();

        var tableColumnsFromDb = SelectCommandUtility.ToSelect(tableName, where, values);
        var reader = await dbConnection.ExecuteReaderAsync(tableColumnsFromDb);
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
    ///     Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> table rows are loaded as inserted.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableWithName(this DapperContext context,
        string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        return context.LoadTableWithConnection(context.ConnectionStringToRead,
            tableName, asInserted, where, values);
    }
}