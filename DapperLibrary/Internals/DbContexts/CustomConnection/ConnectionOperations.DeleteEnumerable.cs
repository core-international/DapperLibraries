using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class ConnectionOperations
{
    public int DeleteEnumerable<T>(string connectionStringName, IEnumerable<T> values,
        string? tableName = null)
    {
        return dapperContext.LowLevel.DeleteEnumerable(connectionStringName, values, tableName);
    }

    public Task<int> DeleteEnumerableAsync<T>(string connectionStringName,
        IEnumerable<T> values, string? tableName = null)
    {
        return dapperContext.LowLevel.DeleteEnumerableAsync(connectionStringName, values, tableName);
    }
}
