using System.Data;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.DbContexts;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class LoadDataTableFromSelectExtension
{
    public static DataTable LoadDataTableFromSelectWithConnection(this DapperContext context,
        string connectionStringName, string select,
        params object[] values)
    {
        return context.RunAsync(() => context.LoadDataTableFromSelectWithConnectionAsync(connectionStringName, select, values)).WaitForTask();
    }

    public static async Task<DataTable> LoadDataTableFromSelectWithConnectionAsync(this DapperContext context,
        string connectionStringName, string select,
        params object[] values)
    {
        using var dataReader = await context.GetDataReaderWithConnectionAsync(connectionStringName, select, values);
        var table = new DataTable();
        if (dataReader != null)
        {
            table.Load(dataReader);
        }

        return table;
    }
}