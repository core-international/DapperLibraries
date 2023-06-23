using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class DeleteRowsByPrimaryKeysExtension
{
    public static int DeleteRowsByPrimaryKeys(this DapperContext dapperContext,
        DataTable dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.DeleteRowsByPrimaryKeysWithConnection(dapperContext.ConnectionStringToRead,
            dataTable, progressNotifier);
    }

    public static Task<int> DeleteRowsByPrimaryKeysAsync(this DapperContext dapperContext,
        DataTable dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        return dapperContext.DeleteRowsByPrimaryKeysWithConnectionAsync(dapperContext.ConnectionStringToRead,
            dataTable, progressNotifier);
    }
}