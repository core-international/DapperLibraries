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
    /// <param name="tableRow">The loaded entity table row.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static void DeleteRowByPrimaryKey(this DapperContext dapperContext, DataRow tableRow,
        IProgressNotifier progressNotifier)
    {
        dapperContext.DeleteRowByPrimaryKeyWithConnection(tableRow, dapperContext.ConnectionStringToRead,
            progressNotifier);
    }

    /// <summary>
    ///     Deletes the row by primary key asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="tableRow">The table row.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <returns>Task.</returns>
    public static Task DeleteRowByPrimaryKeyAsync(this DapperContext dapperContext, DataRow tableRow,
        IProgressNotifier progressNotifier)
    {
        return dapperContext.DeleteRowByPrimaryKeyWithConnectionAsync(tableRow, dapperContext.ConnectionStringToRead,
            progressNotifier);
    }
}