using System.Data;
using Dapper;
using DapperLibrary.DbContexts;
using DapperLibrary.Statements;
using System.Threading.Tasks;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Extensions.Data.Access;

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
/// LoadExtension class.
/// </summary>
public static partial class LoadExtension
{
    /// <summary>
    /// Filters the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadDataTable(this DapperContext dapperContext, DataTable dataTable, string where, params object[] values)
    {
        return LoadDataTableWithConnection(dapperContext, dapperContext.ConnectionStringToRead, dataTable, where, values);
    }

    /// <summary>
    /// Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringToRead">The connection string to read.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInsert">if set to <c>true</c> [as insert].</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableWithNameAndConnection(this DapperContext context, string connectionStringToRead, string tableName, bool asInsert=false, string where = "1=1", params object[] values)
    {
        return context.LoadTableWithConnection(connectionStringToRead, tableName, asInsert, where, values);
    }

    /// <summary>
    /// Filters the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> LoadDataTableWithConnectionAsync(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, string where = "1=1", params object[] values)
    {
        using var dbConnection = dapperContext.CreateConnection(connectionStringName);
        await dbConnection.OpenAsync();
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.CommandText = dataTable.ToSelect(where, values);
        var reader = await dbCommand.ExecuteReaderAsync();
        var table = reader.ToDataTable();
        table.TableName = dataTable.TableName;
        return table;
    }

    /// <summary>
    /// Loads the table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadDataTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        DataTable dataTable, string where = "1=1", params object[] values)
    {
        return dapperContext.LoadTableWithConnectionAsync(connectionStringName, dataTable.TableName, false, where, values).Result;
    }

    /// <summary>
    /// Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> LoadTableWithConnectionAsync(this DapperContext context, string connectionStringName, string tableName,
        string where = "1=1", params object[] values)
    {
        return await context.LoadTableWithConnectionAsync(connectionStringName, tableName, false, where, values);
    }

    /// <summary>
    /// Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableWithConnection(this DapperContext context, string connectionStringName, string tableName,
        string where = "1=1", params object[]values)
    {
        return context.LoadTableWithConnection(connectionStringName, tableName, false, where, values);
    }

    /// <summary>
    /// Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> table rows are loaded as inserted.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> LoadTableWithConnectionAsync(this DapperContext context, string connectionStringName, string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        using var dbConnection = context.CreateConnection(connectionStringName);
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
    /// Loads the table.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="asInserted">if set to <c>true</c> [as inserted].</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable LoadTableWithConnection(this DapperContext context, string connectionStringName, string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        return context.LoadTableWithConnectionAsync(connectionStringName, tableName, asInserted, where).Result;
    }
}