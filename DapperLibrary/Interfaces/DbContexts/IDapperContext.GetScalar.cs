using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public partial interface IDapperContext
{
    public T? GetScalar<T>(string? commandText, params object?[] values);
    Task<T?> GetScalarAsync<T>(string? commandText, params object?[] values);
    T? GetScalarWithConnection<T>(string connectionStringName, string? commandText, params object?[] values);
    Task<T?> GetScalarWithConnectionAsync<T>(string connectionStringName, string? commandText, params object?[] values);
    public T? GetScalar<T>(string? commandText, CommandType commandType, params object?[] values);
    Task<T?> GetScalarAsync<T>(string? commandText, CommandType commandType, params object?[] values);
    T? GetScalarWithConnection<T>(string connectionStringName, string? commandText, CommandType commandType, params object?[] values);
    Task<T?> GetScalarWithConnectionAsync<T>(string connectionStringName, string? commandText, CommandType commandType, params object?[] values);
}