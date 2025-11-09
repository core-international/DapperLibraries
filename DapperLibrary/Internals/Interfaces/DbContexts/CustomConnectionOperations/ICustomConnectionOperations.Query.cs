using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    T? QuerySingle<T>(string connectionStringName, string? commandText, params object[] values);
    Task<T> QuerySingleAsync<T>(string connectionStringName, string? commandText, params object[] values);
    IEnumerable<T>? Query<T>(string connectionStringName, string? commandText, params object[] values);
    Task<IEnumerable<T>?> QueryAsync<T>(string connectionStringName, string? commandText, params object[] values);
}
