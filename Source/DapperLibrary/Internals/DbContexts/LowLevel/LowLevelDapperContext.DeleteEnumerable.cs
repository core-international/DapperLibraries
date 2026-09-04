using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial class LowLevelDapperContext
{
    public int DeleteEnumerable<T>(IEnumerable<T> values, string? tableName = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) = Delete(value, tableName, commandText);
            n += r;
        }

        return n;
    }

    public async Task<int> DeleteEnumerableAsync<T>(IEnumerable<T> values, string? tableName = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) = await DeleteAsync(value, tableName, commandText);
            n += r;
        }

        return n;
    }

    public int DeleteEnumerable<T>(string connectionStringName, IEnumerable<T> values,
        string? tableName = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) =
                Delete(connectionStringName, value, tableName, commandText);
            n += r;
        }

        return n;
    }

    public async Task<int> DeleteEnumerableAsync<T>(string connectionStringName, 
        IEnumerable<T> values, string? tableName = null)
    {
        var n = 0;
        string? commandText = null;
        foreach (var value in values)
        {
            (var r, commandText) =
                await DeleteAsync(connectionStringName, value, tableName, commandText);
            n += r;
        }

        return n;
    }

}