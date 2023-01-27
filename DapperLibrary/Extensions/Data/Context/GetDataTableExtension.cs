using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetDataTableExtension
{
    /// <summary>
    ///     Gets the data table.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns></returns>
    public static DataTable GetDataTableWithConnection(this DapperContext context, string connectionStringName,
        string commandText, params object[] values)
    {
        return context.Run(() => context.GetDataTableWithConnectionAsync(connectionStringName, commandText, values)).Result;
    }

    /// <summary>
    ///     Gets a data table using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> GetDataTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        string commandText, params object[] values)
    {
        using DbDataReader dataReader =
            await dapperContext.GetDataReaderWithConnectionAsync(connectionStringName, commandText, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }
}