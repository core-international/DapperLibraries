using System;
using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts;
using System.Threading.Tasks;
using DapperLibrary.Extensions.Data.Conversion;

using DapperLibrary.Extensions.Data.Access;

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
/// GetExtension class.
/// </summary>
public static partial class GetExtension
{
    /// <summary>
    ///     Gets a data reader using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>IDataReader.</returns>
    public static async Task<IDataReader> GetDataReaderWithConnectionAsync(this DapperContext dapperContext, string connectionStringName,
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var dbCommand = dbConnection.CreateCommand();
#if !NET35 && !NET40
        await dbConnection.OpenAsync();
        dbCommand.PrepareCommandParameters(commandText, values);

        var dataReader = await dbCommand.ExecuteReaderAsync(CommandBehavior.CloseConnection);
#else
        await dbConnection.OpenAsync();
        dbCommand.PrepareCommandParameters(commandText, values);
        IDataReader dataReader = null!;
        var task = new Task(() => { dataReader = dbCommand.ExecuteReader(CommandBehavior.CloseConnection); });
#pragma warning disable CS0618
        task.Start();
#pragma warning restore CS0618
        await task;
#endif

        return dataReader;
    }

    /// <summary>
    /// Gets the data reader.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns></returns>
    public static IDataReader GetDataReaderWithConnection(this DapperContext dapperContext,
        string connectionStringName,
        string commandText, params object[] values)
    {
        return dapperContext.GetDataReaderWithConnectionAsync(connectionStringName,
            commandText, values).Result;
    }

    /// <summary>
    ///     Gets a data table using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> GetDataTableWithConnectionAsync(this DapperContext dapperContext, string connectionStringName,
        string commandText, params object[] values)
    {
        var dataReader = await dapperContext.GetDataReaderWithConnectionAsync(connectionStringName, commandText, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    /// <summary>
    /// Gets the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns></returns>
    public static DataTable GetDataTableWithConnection(this DapperContext dapperContext, string connectionStringName,
        string commandText, params object[] values)
    {
        return dapperContext.GetDataTableWithConnectionAsync(connectionStringName, commandText, values).Result;
    }

    /// <summary>
    ///     Gets a scalar value using the commandText.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Nullable&lt;T&gt;.</returns>
    public static async Task<T?> GetScalarWithConnectionAsync<T>(this DapperContext dapperContext, string connectionStringName,
        string commandText, params object[] values)
    {
        using var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var dbCommand = dbConnection.CreateCommand();
        await dbConnection.OpenAsync();
        dbCommand.PrepareCommandParameters(commandText, values);
#if NETSTANDARD || NET45
        T? executeScalarAsync = (T?)await dbCommand.ExecuteScalarAsync();
#else
        T? executeScalarAsync = (T?)await dbCommand.ExecuteScalarAsync<T>();
#endif
        return executeScalarAsync;
    }

    /// <summary>
    /// Gets the scalar.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns></returns>
    public static T? GetScalarWithConnection<T>(this DapperContext dapperContext, string connectionStringName,
        string commandText, params object[] values)
    {
        return dapperContext.GetScalarWithConnectionAsync<T>(connectionStringName, commandText, values).Result;
    }

    /// <summary>
    ///     Gets the table columns from database.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns>DataColumnCollection.</returns>
    public static async Task<DataColumnCollection> GetTableColumnsFromDbWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable)
    {
        using var dbConnection = dapperContext.CreateConnection(connectionStringName);
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.CommandText = dataTable.ToSelect();
#if !NET35 && !NET40
        await dbConnection.OpenAsync();
        var dataReader = await dbCommand.ExecuteReaderAsync(CommandBehavior.CloseConnection);
#else
        await dbConnection.OpenAsync();
        DbDataReader dataReader = null!;
        var task = new Task(() => { dataReader = dbCommand.ExecuteReader(CommandBehavior.CloseConnection); });
#pragma warning disable CS0618
        task.Start();
#pragma warning restore CS0618
        await task;
#endif
        var table = dataReader.ToDataTable();
        return table.Columns;
    }

    /// <summary>
    /// Gets the table columns from database.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns></returns>
    public static DataColumnCollection GetTableColumnsFromDbWithConnection(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable)
    {

/* Unmerged change from project 'DapperLibrary (net45)'
Before:
        return GetTableColumnsFromDbWithConnectionAsync(dapperContext,
            connectionStringName, dataTable).Result;
After:
        return GetTableColumnsFromDbWithConnectionAsync(connectionStringName, dataTable).Result;
*/

/* Unmerged change from project 'DapperLibrary (netstandard2.0)'
Before:
        return GetTableColumnsFromDbWithConnectionAsync(dapperContext,
            connectionStringName, dataTable).Result;
After:
        return GetTableColumnsFromDbWithConnectionAsync(connectionStringName, dataTable).Result;
*/

/* Unmerged change from project 'DapperLibrary (net40)'
Before:
        return GetTableColumnsFromDbWithConnectionAsync(dapperContext,
            connectionStringName, dataTable).Result;
After:
        return GetTableColumnsFromDbWithConnectionAsync(connectionStringName, dataTable).Result;
*/

/* Unmerged change from project 'DapperLibrary (netstandard2.1)'
Before:
        return GetTableColumnsFromDbWithConnectionAsync(dapperContext,
            connectionStringName, dataTable).Result;
After:
        return GetTableColumnsFromDbWithConnectionAsync(connectionStringName, dataTable).Result;
*/
        return dapperContext.GetTableColumnsFromDbWithConnectionAsync(            connectionStringName, dataTable).Result;
    }
}