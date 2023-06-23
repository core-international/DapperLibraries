using System.Data;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class DeleteRowByPrimaryKeyExtension
{
    public static void DeleteRowByPrimaryKeyWithConnection(this DapperContext context, DataRow tableRow,
        string connectionStringName, IProgressNotifier progressNotifier)
    {
        context.RunAsync(() => context.DeleteRowByPrimaryKeyWithConnectionAsync(tableRow, connectionStringName, progressNotifier)).WaitForTask();
    }

    public static async Task DeleteRowByPrimaryKeyWithConnectionAsync(this DapperContext dapperContext,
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
    }
}