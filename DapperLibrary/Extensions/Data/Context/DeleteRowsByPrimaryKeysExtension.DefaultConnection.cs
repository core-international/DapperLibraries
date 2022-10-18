using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class DeleteRowsByPrimaryKeysExtension
{
    /// <summary>
    ///     Deletes the rows by primary keys.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static int DeleteRowsByPrimaryKeys(this DapperContext dapperContext,
        DataTable dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.DeleteRowsByPrimaryKeysWithConnection(dapperContext.ConnectionStringToRead,
            dataTable, progressNotifier);
    }

    /// <summary>
    ///     Deletes the rows by primary keys asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <returns>Task&lt;System.Int32&gt;.</returns>
    public static Task<int> DeleteRowsByPrimaryKeysAsync(this DapperContext dapperContext,
        DataTable dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.DeleteRowsByPrimaryKeysWithConnectionAsync(dapperContext.ConnectionStringToRead,
            dataTable, progressNotifier);
    }
}