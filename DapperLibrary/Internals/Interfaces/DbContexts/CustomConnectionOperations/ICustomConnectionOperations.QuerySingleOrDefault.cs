using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    T? QueryFirstOrDefault<T>(string connectionStringName, string? commandText, params object[] values);
    Task<T?> QueryFirstOrDefaultAsync<T>(string connectionStringName, string? commandText, params object[] values);
    T? QueryFirstOrDefault<T>(string connectionStringName, string commandText, CommandType commandType,
        params object[] values);
    Task<T?> QueryFirstOrDefaultAsync<T>(string connectionStringName, string commandText, CommandType commandType,
        object[] values);
}
