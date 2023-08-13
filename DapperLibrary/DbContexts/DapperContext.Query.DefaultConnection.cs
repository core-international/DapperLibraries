using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual IEnumerable<T>? Query<T>(string? commandText, object values, CommandType? commandType = null,
        ILogger? logger = null)
    {
        return QueryWithConnection<T>(ConnectionStringToRead, commandText, values, commandType, logger);
    }

    public virtual async Task<IEnumerable<T>?> QueryAsync<T>(string? commandText, object values, CommandType? commandType = null,
        ILogger? logger = null)
    {
        return await QueryWithConnectionAsync<T>(ConnectionStringToRead, commandText, values, commandType, logger);
    }

    public virtual T? QueryFirstOrDefault<T>(string? commandText, object values, CommandType? commandType = null,
        ILogger? logger = null)
    {
        return QueryFirstOrDefaultWithConnection<T>(ConnectionStringToRead, commandText, values, commandType, logger);
    }

    public virtual async Task<T?> QueryFirstOrDefaultAsync<T>(string? commandText, object values, CommandType? commandType = null,
        ILogger? logger = null)
    {
        return await QueryFirstOrDefaultWithConnectionAsync<T>(ConnectionStringToRead, commandText, values, commandType, logger);
    }
}