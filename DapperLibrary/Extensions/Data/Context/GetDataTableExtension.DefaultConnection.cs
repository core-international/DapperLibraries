using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Extensions.Data.Manipulation;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetDataTableExtension
{
    /// <summary>
    ///     Gets the data table.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static DataTable GetDataTable(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        using var dataReader =
            dapperContext.GetDataReaderWithConnection(dapperContext.ConnectionStringToRead, commandText, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    /// <summary>
    ///     Gets a data table using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> GetDataTableAsync(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        using var dataReader =
            await dapperContext.GetDataReaderWithConnectionAsync(dapperContext.ConnectionStringToRead, commandText,
                values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    public static DataTable ReadDataTableByPrimaryKeys(this DapperContext dapperContext, DataTable sourceTable)
    {
        return dapperContext.ReadDataTableByPrimaryKeysWithConnection(dapperContext.ConnectionStringToRead, sourceTable);
    }
}