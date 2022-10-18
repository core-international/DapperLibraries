using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class DeleteRowByPrimaryKeyExtension
{
    /// <summary>
    ///     Deletes the row by primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="tableRow">The table row.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void DeleteRowByPrimaryKeyWithConnection(this DapperContext dapperContext, DataRow tableRow,
        string connectionStringName, IProgressNotifier progressNotifier)
    {
        dapperContext.DeleteRowByPrimaryKeyWithConnectionAsync(tableRow, connectionStringName, progressNotifier).Wait();
    }

    /// <summary>
    ///     Deletes the row by primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="tableRow">The loaded entity table row.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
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