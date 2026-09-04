using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial class LowLevelDapperContext
{

    public async Task<(int N, string CommandText)> SaveAsync<T>(T value, string? tableName,
        string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (await SaveEnumerableUsingCommandTextAsync(new[] { value }, commandText, value, 
            tableName), commandText);
    }

    public (int N, string CommandText) Save<T>(T value, string? tableName,
        string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (SaveEnumerableUsingCommandText(new[] { value }, commandText, value, tableName), commandText);
    }

    public async Task<(int N, string CommandText)> SaveAsync<T>(string connectionStringName,
        T value, string? tableName, string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (
            await SaveEnumerableUsingCommandTextAsync(connectionStringName, new[] { value }, 
                commandText, value, tableName),
            commandText);
    }

    public (int N, string CommandText) Save<T>(string connectionStringName, T value,
        string? tableName, string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (SaveEnumerableUsingCommandText(connectionStringName, new[] { value }, 
                commandText, value, tableName),
            commandText);
    }
}