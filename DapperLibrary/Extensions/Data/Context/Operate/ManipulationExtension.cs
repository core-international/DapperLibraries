using System.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context.Operate;

public static class ManipulationExtension
{
    /// <summary>
    ///     Gets a data reader using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>IDataReader.</returns>
    public static IDataReader GetDataReader(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.GetDataReaderWithConnection(dapperContext.ConnectionStringToRead, commandText, values);
    }

    /// <summary>
    ///     Gets a data table using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable GetDataTable(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.GetDataTableWithConnection(dapperContext.ConnectionStringToRead, commandText, values);
    }

    /// <summary>
    ///     Gets a scalar value using the commandText.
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
}