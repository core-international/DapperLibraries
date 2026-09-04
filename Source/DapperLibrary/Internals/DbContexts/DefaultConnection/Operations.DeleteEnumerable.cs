using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class Operations
{
    public int DeleteEnumerable<T>(IEnumerable<T> values, string? tableName = null)
    {
        return dapperContext.LowLevel.DeleteEnumerable(values, tableName);
    }

    public Task<int> DeleteEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null)
    {
        return dapperContext.LowLevel.DeleteEnumerableAsync(values, tableName);
    }
}
