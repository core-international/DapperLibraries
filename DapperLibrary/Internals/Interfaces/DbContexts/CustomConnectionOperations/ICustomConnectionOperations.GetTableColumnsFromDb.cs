using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    DataColumnCollection? GetTableColumnsFromDb(string connectionStringName, DataTable? dataTable);
    Task<DataColumnCollection?> GetTableColumnsFromDbAsync(string connectionStringName, DataTable? dataTable);
}
