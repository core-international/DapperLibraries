using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial interface ILowLevelDapperContext
{
    Task<(int N, string CommandText)> DeleteAsync<T>(T value, string? tableName, string? commandText);

    (int N, string CommandText) Delete<T>(T value, string? tableName, string? commandText);

    Task<(int N, string CommandText)> DeleteAsync<T>(string connectionStringName,
        T value, string? tableName, string? commandText);

    (int N, string CommandText) Delete<T>(string connectionStringName, T value,
        string? tableName, string? commandText);

}