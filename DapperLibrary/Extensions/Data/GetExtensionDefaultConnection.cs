using System;
using System.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data;

/// <summary>
/// GetExtension class.
/// </summary>
public static class GetExtensionDefaultConnection
{
    public static IDataReader GetDataReader(this DapperContext dapperContext, 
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
}