using System.Data;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetDataTableExtension
{
    public static DataTable GetDataTable(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        using var dataReader =
            dapperContext.GetDataReaderWithConnection(dapperContext.ConnectionStringToRead, commandText, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    public static async Task<DataTable?> GetDataTableAsync(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        using var dataReader =
            await dapperContext.GetDataReaderWithConnectionAsync(dapperContext.ConnectionStringToRead, commandText,
                values);
        if (dataReader != null)
        {
            var dataTable = dataReader.ToDataTable();
            return dataTable;
        }

        return null;
    }

    public static Task<DataTable?> ReadDataTableByPrimaryKeysAsync(this DapperContext dapperContext, DataTable sourceTable)
    {
        return dapperContext.ReadDataTableByPrimaryKeysWithConnectionAsync(dapperContext.ConnectionStringToRead, sourceTable);
    }

    public static DataTable? ReadDataTableByPrimaryKeys(this DapperContext dapperContext, DataTable sourceTable)
    {
        return dapperContext.RunAsync(()=>dapperContext.ReadDataTableByPrimaryKeysWithConnectionAsync(dapperContext.ConnectionStringToRead, sourceTable)).WaitForTask();
    }
}