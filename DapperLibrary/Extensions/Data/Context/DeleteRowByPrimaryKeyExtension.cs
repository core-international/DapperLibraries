using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;

namespace DapperLibrary.Data.Context;

public static partial class DeleteRowByPrimaryKeyExtension
{
    public static string DeleteRowByPrimaryKeyWithConnection(this IDapperContext context, DataRow tableRow,
        string connectionStringName, IProgressNotifier progressNotifier)
    {
        var runAsync = context.Runner.ExecuteAsync(() => context.DeleteRowByPrimaryKeyWithConnectionAsync(tableRow, connectionStringName, progressNotifier));
        WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
        return runAsync.Result;
    }

    public static async Task<string> DeleteRowByPrimaryKeyWithConnectionAsync(this IDapperContext dapperContext,
        DataRow tableRow,
        string connectionStringName, IProgressNotifier progressNotifier)
    {
        var clonedTable = tableRow.Table.Clone();

        var dataRow = clonedTable.NewRow();
        dataRow.ItemArray = tableRow.ItemArray;
        clonedTable.Rows.Add(dataRow);
        await dapperContext.DeleteRowsByPrimaryKeysWithConnectionAsync(connectionStringName, clonedTable,
            progressNotifier);
        tableRow.AcceptChanges();
        return string.Empty;
    }
}