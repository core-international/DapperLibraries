using System.Threading.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial class LowLevelDapperContext
{
    public async Task<(int N, string CommandText)> DeleteAsync<T>(T value, string? tableName, ILogger? logger,
        string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (await SaveEnumerableUsingCommandTextAsync(new T[0], commandText, value, tableName, logger), commandText);
    }

    public (int N, string CommandText) Delete<T>(T value, string? tableName, ILogger? logger,
        string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (SaveEnumerableUsingCommandText(new T[0], commandText, value, tableName, logger), commandText);
    }

    public async Task<(int N, string CommandText)> DeleteWithConnectionAsync<T>(string connectionStringName,
        T value, string? tableName,
        ILogger? logger, string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (await SaveEnumerableUsingCommandTextWithConnectionAsync(connectionStringName, new T[0], commandText, value, tableName, logger),
            commandText);
    }

    public (int N, string CommandText) DeleteWithConnection<T>(string connectionStringName, T value,
        string? tableName, ILogger? logger,
        string? commandText)
    {
        commandText ??= parent.GetSelectCommandText(value, ref tableName);
        return (SaveEnumerableUsingCommandTextWithConnection(connectionStringName, new T[0], commandText, value, tableName, logger), commandText);
    }

}