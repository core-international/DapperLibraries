using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetTableColumnsFromDbExtension
{
    public static DataColumnCollection? GetTableColumnsFromDb(this DapperContext dapperContext,
        DataTable dataTable)
    {
        return dapperContext.GetTableColumnsFromDbWithConnection(dapperContext.ConnectionStringToRead, dataTable);
    }

    public static Task<DataColumnCollection?> GetTableColumnsFromDbAsync(this DapperContext dapperContext,
        DataTable dataTable)
    {
        return GetTableColumnsFromDbWithConnectionAsync(dapperContext, dapperContext.ConnectionStringToRead, dataTable);
    }
}