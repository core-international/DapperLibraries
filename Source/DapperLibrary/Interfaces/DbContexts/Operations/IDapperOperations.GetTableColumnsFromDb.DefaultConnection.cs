using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public partial interface IDapperOperations
{
    DataColumnCollection? GetTableColumnsFromDb(DataTable? dataTable);
    Task<DataColumnCollection?> GetTableColumnsFromDbAsync(DataTable? dataTable);
}
