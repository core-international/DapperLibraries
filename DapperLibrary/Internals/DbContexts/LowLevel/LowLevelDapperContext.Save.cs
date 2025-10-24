using System.Threading.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial class LowLevelDapperContext
{

    public async Task<(int N, string CommandText)> SaveAsync<T>(T value, string? tableName, ILogger? logger,
        string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (await SaveEnumerableUsingCommandTextAsync(new[] { value }, commandText, value, tableName, logger), commandText);
    }

    public (int N, string CommandText) Save<T>(T value, string? tableName, ILogger? logger,
        string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (SaveEnumerableUsingCommandText(new[] { value }, commandText, value, tableName, logger), commandText);
    }

    public async Task<(int N, string CommandText)> SaveWithConnectionAsync<T>(string connectionStringName,
        T value, string? tableName,
        ILogger? logger, string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (
            await SaveEnumerableUsingCommandTextWithConnectionAsync(connectionStringName, new[] { value }, commandText, value, tableName, logger),
            commandText);
    }

    public (int N, string CommandText) SaveWithConnection<T>(string connectionStringName, T value,
        string? tableName, ILogger? logger,
        string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (SaveEnumerableUsingCommandTextWithConnection(connectionStringName, new[] { value }, commandText, value, tableName, logger),
            commandText);
    }
}