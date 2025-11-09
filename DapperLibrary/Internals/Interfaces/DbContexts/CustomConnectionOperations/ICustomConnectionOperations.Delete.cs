using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    int Delete<T>(string connectionStringName, T value, string? tableName = null);
    Task<int> DeleteAsync<T>(string connectionStringName, T value, string? tableName = null);
}
