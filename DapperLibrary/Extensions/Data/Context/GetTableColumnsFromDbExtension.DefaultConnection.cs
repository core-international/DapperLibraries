using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Context;

public static partial class GetTableColumnsFromDbExtension
{
    public static DataColumnCollection? GetTableColumnsFromDb(this IDapperContext dapperContext,
        DataTable? dataTable)
    {
        return dapperContext.GetTableColumnsFromDbWithConnection(dapperContext.ConnectionStringToRead, dataTable);
    }

    public static Task<DataColumnCollection?> GetTableColumnsFromDbAsync(this IDapperContext dapperContext,
        DataTable? dataTable)
    {
        return GetTableColumnsFromDbWithConnectionAsync(dapperContext, dapperContext.ConnectionStringToRead, dataTable);
    }
}