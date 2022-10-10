using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Extensions.Data.Conversion;

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
/// GetExtension class.
/// </summary>
public static partial class GetExtension
{
    public static DbDataReader GetDataReader(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
        var dbCommand = dbConnection.CreateCommand();
        dbConnection.Open();
        dbCommand.PrepareCommandParameters(commandText, values);

        var dataReader = dbCommand.ExecuteReader(CommandBehavior.CloseConnection);
        return dataReader;
    }

    /// <summary>
    ///     Gets a data reader using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>IDataReader.</returns>
    public static async Task<IDataReader> GetDataReaderAsync(this DapperContext dapperContext, 
        string commandText, params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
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
    /// Gets the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable GetDataTable(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        var dataReader = dapperContext.GetDataReaderWithConnection(dapperContext.ConnectionStringToRead, commandText, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    /// <summary>
    ///     Gets a data table using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> GetDataTableAsync(this DapperContext dapperContext, 
        string commandText, params object[] values)
    {
        var dataReader = await dapperContext.GetDataReaderWithConnectionAsync(dapperContext.ConnectionStringToRead, commandText, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    /// <summary>
    /// Gets the scalar.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Nullable&lt;T&gt;.</returns>
    public static T? GetScalar<T>(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.GetScalarWithConnection<T>(dapperContext.ConnectionStringToRead, commandText, values);
    }

    /// <summary>
    ///     Gets a scalar value using the commandText.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.Nullable&lt;T&gt;.</returns>
    public static async Task<T?> GetScalarAsync<T>(this DapperContext dapperContext, 
        string commandText, params object[] values)
    {
        using var dbConnection = dapperContext.CreateConnection(dapperContext.ConnectionStringToRead);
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
    /// Gets the table columns from database.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns>DataColumnCollection.</returns>
    public static DataColumnCollection GetTableColumnsFromDb(this DapperContext dapperContext,
        DataTable dataTable)
    {
        return dapperContext.GetTableColumnsFromDbWithConnection(dapperContext.ConnectionStringToRead, dataTable);
    }

    /// <summary>
    /// Gets the table columns from database asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns>Task&lt;DataColumnCollection&gt;.</returns>
    public static Task<DataColumnCollection> GetTableColumnsFromDbAsync(this DapperContext dapperContext,
        DataTable dataTable)
    {
        return GetTableColumnsFromDbWithConnectionAsync(dapperContext, dapperContext.ConnectionStringToRead, dataTable);
    }
}