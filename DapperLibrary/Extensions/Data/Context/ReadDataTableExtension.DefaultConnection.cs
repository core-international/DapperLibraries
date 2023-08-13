using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static partial class ReadDataTableExtension
{
    public static Task<DataTable?> ReadDataTableByPrimaryKeysAsync(this IDapperContext dapperContext, DataTable sourceTable)
    {
        return dapperContext.ReadDataTableByPrimaryKeysWithConnectionAsync(dapperContext.ConnectionStringToRead, sourceTable);
    }

    public static DataTable? ReadDataTableByPrimaryKeys(this IDapperContext context, DataTable sourceTable)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.ReadDataTableByPrimaryKeysWithConnectionAsync(context.ConnectionStringToRead, sourceTable));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }
}