using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class Operations
{
    public DataColumnCollection? GetTableColumnsFromDb(DataTable? dataTable)
    {
        return dapperContext.ConnectionOperations.GetTableColumnsFromDb(dapperContext.ConnectionStringToRead, dataTable);
    }

    public Task<DataColumnCollection?> GetTableColumnsFromDbAsync(DataTable? dataTable)
    {
        return dapperContext.ConnectionOperations.GetTableColumnsFromDbAsync(dapperContext.ConnectionStringToRead, dataTable);
    }
}
