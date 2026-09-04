using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    T? QueryFirstOrDefaultAndCommandType<T>(string connectionStringName, string? commandText, CommandType commandType, params object[] values);
    Task<T?> QueryFirstOrDefaultAndCommandTypeAsync<T>(string connectionStringName, string? commandText, CommandType commandType, params object[] values);
    T? QuerySingleAndCommandType<T>(string connectionStringName, string? commandText, CommandType commandType, params object[] values);
    Task<T?> QuerySingleAndCommandTypeAsync<T>(string connectionStringName, string? commandText, CommandType commandType, params object[] values);
    IEnumerable<T>? QueryAndCommandType<T>(string connectionStringName, string? commandText, CommandType commandType, params object[] values);
    Task<IEnumerable<T>?> QueryAndCommandTypeAsync<T>(string connectionStringName, string? commandText, CommandType commandType, params object[] values);
}
