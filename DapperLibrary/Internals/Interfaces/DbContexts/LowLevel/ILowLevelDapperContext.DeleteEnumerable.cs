using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial interface ILowLevelDapperContext
{
    int DeleteEnumerable<T>(IEnumerable<T> values, string? tableName = null);

    Task<int> DeleteEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null);

    int DeleteEnumerable<T>(string connectionStringName, IEnumerable<T> values, 
        string? tableName = null);

    Task<int> DeleteEnumerableAsync<T>(string connectionStringName, IEnumerable<T> values,
        string? tableName = null);

}