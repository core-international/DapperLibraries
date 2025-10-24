using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts.LowLevel;

public partial interface ILowLevelDapperContext
{
    Task<(int N, string CommandText)> DeleteAsync<T>(T value, string? tableName, ILogger? logger,
        string? commandText);

    (int N, string CommandText) Delete<T>(T value, string? tableName, ILogger? logger,
        string? commandText);

    Task<(int N, string CommandText)> DeleteWithConnectionAsync<T>(string connectionStringName,
        T value, string? tableName,
        ILogger? logger, string? commandText);

    (int N, string CommandText) DeleteWithConnection<T>(string connectionStringName, T value,
        string? tableName, ILogger? logger,
        string? commandText);

}