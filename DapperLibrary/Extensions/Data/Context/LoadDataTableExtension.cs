using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Access;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Statements;

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
///     LoadExtension class.
/// </summary>
public static partial class LoadDataTableExtension
{
    /// <summary>
    ///     Filters the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="where">The where.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> LoadDataTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        DataTable dataTable, string where = "1=1", params object[] values)
    {
        var dbConnection = dapperContext.CreateConnection(connectionStringName);
        await DbConnectionUtility.OpenConnectionAsync(dbConnection);
        var dbCommand = dbConnection.CreateCommand();
        dbCommand.CommandText = dataTable.ToSelect(dapperContext.DatabaseModel, where, values);
        using var reader = await dbCommand.ExecuteReaderAsync();
        var table = reader.ToDataTable();
        table.TableName = dataTable.TableName;
        return table;
    }
}