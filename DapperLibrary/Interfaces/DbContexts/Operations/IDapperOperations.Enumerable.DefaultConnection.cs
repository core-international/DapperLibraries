using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public partial interface IDapperOperations
{
    int DeleteEnumerable<T>(IEnumerable<T> values, string? tableName = null);
    Task<int> DeleteEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null);
}
