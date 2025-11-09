using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public partial interface IDapperOperations
{
    int Save<T>(T value, string? tableName = null);
    Task<int> SaveAsync<T>(T value, string? tableName = null);
}
