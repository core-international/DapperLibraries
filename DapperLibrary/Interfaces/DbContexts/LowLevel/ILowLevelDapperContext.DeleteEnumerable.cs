using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts.LowLevel;

public partial interface ILowLevelDapperContext
{
    int DeleteEnumerable<T>(IEnumerable<T> values, string? tableName = null,
        ILogger? logger = null);

    Task<int> DeleteEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null,
        ILogger? logger = null);

    int DeleteEnumerableWithConnection<T>(string connectionStringName, IEnumerable<T> values, string? tableName = null,
        ILogger? logger = null);

    Task<int> DeleteEnumerableWithConnectionAsync<T>(string connectionStringName, IEnumerable<T> values,
        string? tableName = null, ILogger? logger = null);

}