using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

#if NET35 || NET40 || NET45 || NET461
extern alias ms;
using ConnectionModelAlias = ms::System.Configuration.ConnectionStringSettings;

#else
using ConnectionModelAlias = System.Configuration.ConnectionStringSettings;
#endif

public interface IDapperContextUsingParameters
{
    ConnectionModelAlias? ConnectionStringModel { get; set; }
    IEnumerable<T>? QueryUsingDynamicParameters<T>(string? commandText, object dynamicParameters, CommandType? commandType = null,
        ILogger? logger = null);
    Task<IEnumerable<T>?> QueryUsingDynamicParametersAsync<T>(string? commandText, object dynamicParameters, CommandType? commandType = null,
        ILogger? logger = null);
    IEnumerable<T>? QueryWithConnectionUsingDynamicParameters<T>(string connectionStringName, string? commandText,
        object dynamicParameters, CommandType? commandType = null, ILogger? logger=null);
    Task<IEnumerable<T>?> QueryWithConnectionUsingDynamicParametersAsync<T>(string connectionStringName,
        string? commandText, object dynamicParameters, CommandType? commandType = null, ILogger? logger = null);
    T? QueryFirstOrDefaultUsingDynamicParameters<T>(string? commandText, object dynamicParameters, CommandType? commandType = null,
        ILogger? logger = null);
    Task<T?> QueryFirstOrDefaultUsingDynamicParametersAsync<T>(string? commandText, object dynamicParameters, CommandType? commandType = null,
        ILogger? logger = null);
    T? QueryFirstOrDefaultWithConnectionUsingDynamicParameters<T>(string connectionStringName, string? commandText,
        object? dynamicParameters, CommandType? commandType = null, ILogger? logger = null);
    Task<T?> QueryFirstOrDefaultWithConnectionUsingDynamicParametersAsync<T>(string connectionStringName,
        string? commandText, object parameters, CommandType? commandType = null, ILogger? logger = null);
}