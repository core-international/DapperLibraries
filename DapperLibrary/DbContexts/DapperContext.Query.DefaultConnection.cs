using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual IEnumerable<T>? QueryUsingDynamicParameters<T>(string? commandText, object dynamicParameters, CommandType? commandType = null,
        ILogger? logger = null)
    {
        return QueryWithConnectionUsingDynamicParameters<T>(ConnectionStringToRead, commandText, dynamicParameters, commandType, logger);
    }

    public virtual async Task<IEnumerable<T>?> QueryUsingDynamicParametersAsync<T>(string? commandText, object dynamicParameters, CommandType? commandType = null,
        ILogger? logger = null)
    {
        return await QueryWithConnectionUsingDynamicParametersAsync<T>(ConnectionStringToRead, commandText, dynamicParameters, commandType, logger);
    }

    public virtual T? QueryFirstOrDefaultUsingDynamicParameters<T>(string? commandText, object dynamicParameters, CommandType? commandType = null,
        ILogger? logger = null)
    {
        return QueryFirstOrDefaultWithConnectionUsingDynamicParameters<T>(ConnectionStringToRead, commandText, dynamicParameters, commandType, logger);
    }

    public virtual async Task<T?> QueryFirstOrDefaultUsingDynamicParametersAsync<T>(string? commandText, object dynamicParameters, CommandType? commandType = null,
        ILogger? logger = null)
    {
        return await QueryFirstOrDefaultWithConnectionUsingDynamicParametersAsync<T>(ConnectionStringToRead, commandText, dynamicParameters, commandType, logger);
    }
}