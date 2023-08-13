using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static partial class LoadDataTableFromSelectExtension
{
    public static DataTable? LoadDataTableFromSelectWithConnection(this IDapperContext context,
        string connectionStringName, string? select, params object?[] values)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.LoadDataTableFromSelectWithConnectionAsync(connectionStringName, select, values));

        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<DataTable?> LoadDataTableFromSelectWithConnectionAsync(this IDapperContext context,
        string connectionStringName, string? select, params object?[] values)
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