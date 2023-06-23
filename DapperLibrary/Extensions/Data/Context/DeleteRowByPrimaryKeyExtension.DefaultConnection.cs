using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class DeleteRowByPrimaryKeyExtension
{
    public static void DeleteRowByPrimaryKey(this DapperContext dapperContext, DataRow tableRow,
        IProgressNotifier progressNotifier)
    {
        dapperContext.DeleteRowByPrimaryKeyWithConnection(tableRow, dapperContext.ConnectionStringToRead,
            progressNotifier);
    }

    public static Task DeleteRowByPrimaryKeyAsync(this DapperContext dapperContext, DataRow tableRow,
        IProgressNotifier progressNotifier)
    {
        return dapperContext.DeleteRowByPrimaryKeyWithConnectionAsync(tableRow, dapperContext.ConnectionStringToRead,
            progressNotifier);
    }
}