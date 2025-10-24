using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts.LowLevel;

public partial interface ILowLevelDapperContext
{
    Task<(int N, string CommandText)> SaveAsync<T>(T value, string? tableName, ILogger? logger,
        string? commandText);

    (int N, string CommandText) Save<T>(T value, string? tableName, ILogger? logger,
        string? commandText);

    Task<(int N, string CommandText)> SaveWithConnectionAsync<T>(string connectionStringName,
        T value, string? tableName,
        ILogger? logger, string? commandText);

    (int N, string CommandText) SaveWithConnection<T>(string connectionStringName, T value,
        string? tableName, ILogger? logger,
        string? commandText);
}