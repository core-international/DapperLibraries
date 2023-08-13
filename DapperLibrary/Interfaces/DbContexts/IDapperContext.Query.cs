using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial interface IDapperContext
{
    IEnumerable<T>? Query<T>(string? commandText, object parameters, CommandType? commandType = null,
        ILogger? logger = null);
    Task<IEnumerable<T>?> QueryAsync<T>(string? commandText, object parameters, CommandType? commandType = null,
        ILogger? logger = null);
    IEnumerable<T>? QueryWithConnection<T>(string connectionStringName, string? commandText,
        object parameters, CommandType? commandType = null, ILogger? logger=null);
    Task<IEnumerable<T>?> QueryWithConnectionAsync<T>(string connectionStringName,
        string? commandText, object parameters, CommandType? commandType = null, ILogger? logger = null);
    T? QueryFirstOrDefault<T>(string? commandText, object parameters, CommandType? commandType = null,
        ILogger? logger = null);
    Task<T?> QueryFirstOrDefaultAsync<T>(string? commandText, object parameters, CommandType? commandType = null,
        ILogger? logger = null);
    T? QueryFirstOrDefaultWithConnection<T>(string connectionStringName, string? commandText,
        object parameters, CommandType? commandType = null, ILogger? logger = null);
    Task<T?> QueryFirstOrDefaultWithConnectionAsync<T>(string connectionStringName,
        string? commandText, object parameters, CommandType? commandType = null, ILogger? logger = null);
}