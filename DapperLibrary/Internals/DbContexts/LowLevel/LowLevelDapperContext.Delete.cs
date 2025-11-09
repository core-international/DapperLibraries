using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial class LowLevelDapperContext
{
    public async Task<(int N, string CommandText)> DeleteAsync<T>(T value, string? tableName,
        string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (await SaveEnumerableUsingCommandTextAsync(new T[0], commandText, value, tableName), 
            commandText);
    }

    public (int N, string CommandText) Delete<T>(T value, string? tableName,
        string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (SaveEnumerableUsingCommandText(new T[0], commandText, value, tableName), commandText);
    }

    public async Task<(int N, string CommandText)> DeleteAsync<T>(string connectionStringName,
        T value, string? tableName, string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (await SaveEnumerableUsingCommandTextAsync(connectionStringName, new T[0], 
                commandText, value, tableName),
            commandText);
    }

    public (int N, string CommandText) Delete<T>(string connectionStringName, T value,
        string? tableName, string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (SaveEnumerableUsingCommandText(connectionStringName, new T[0], commandText, 
            value, tableName), commandText);
    }

}