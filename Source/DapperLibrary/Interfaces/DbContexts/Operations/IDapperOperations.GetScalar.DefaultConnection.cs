using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public partial interface IDapperOperations
{
    public T? GetScalar<T>(string? commandText, params object?[] values);
    Task<T?> GetScalarAsync<T>(string? commandText, params object?[] values);
    public T? GetScalar<T>(string? commandText, CommandType commandType, params object?[] values);
    Task<T?> GetScalarAsync<T>(string? commandText, CommandType commandType, params object?[] values);
}