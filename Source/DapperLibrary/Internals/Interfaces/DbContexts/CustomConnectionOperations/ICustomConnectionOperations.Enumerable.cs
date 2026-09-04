using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    int DeleteEnumerable<T>(string connectionStringName, IEnumerable<T> values, string? tableName = null);
    Task<int> DeleteEnumerableAsync<T>(string connectionStringName, IEnumerable<T> values, string? tableName = null);
}
