using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial interface ILowLevelDapperContext
{
    Task<(int N, string CommandText)> SaveAsync<T>(T value, string? tableName, string? commandText);

    (int N, string CommandText) Save<T>(T value, string? tableName, string? commandText);

    Task<(int N, string CommandText)> SaveAsync<T>(string connectionStringName,
        T value, string? tableName, string? commandText);

    (int N, string CommandText) Save<T>(string connectionStringName, T value,
        string? tableName, string? commandText);
}