using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public partial interface IDapperOperations
{
    IEnumerable<T>? Query<T>(string? commandText, params object[] values);
    Task<IEnumerable<T>?> QueryAsync<T>(string? commandText, params object[] values);
    T? QueryFirstOrDefault<T>(string? commandText, params object[] values);
    Task<T?> QueryFirstOrDefaultAsync<T>(string? commandText, params object[] values);
    T? QuerySingle<T>(string? commandText, params object[] values);
    Task<T> QuerySingleAsync<T>(string? commandText, params object[] values);
}
