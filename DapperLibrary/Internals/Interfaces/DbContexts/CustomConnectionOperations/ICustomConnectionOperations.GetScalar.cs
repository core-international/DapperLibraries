using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    T? GetScalar<T>(string connectionStringName, string? commandText, params object?[] values);
    Task<T?> GetScalarAsync<T>(string connectionStringName, string? commandText, 
        params object?[] values);
    T? GetScalar<T>(string connectionStringName, string? commandText, 
        CommandType commandType, params object?[] values);
    Task<T?> GetScalarAsync<T>(string connectionStringName, string? commandText, 
        CommandType commandType, params object?[] values);
}