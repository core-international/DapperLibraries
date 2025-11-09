using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public partial interface IDapperOperations
{
    int Delete<T>(T value, string? tableName = null);
    Task<int> DeleteAsync<T>(T value, string? tableName = null);
}
