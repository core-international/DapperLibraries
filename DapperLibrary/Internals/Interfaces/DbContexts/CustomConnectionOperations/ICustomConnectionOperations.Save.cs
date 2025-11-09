using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    int Save<T>(string connectionStringName, T value, string? tableName = null);
    Task<int> SaveAsync<T>(string connectionStringName, T value, string? tableName = null);
}
