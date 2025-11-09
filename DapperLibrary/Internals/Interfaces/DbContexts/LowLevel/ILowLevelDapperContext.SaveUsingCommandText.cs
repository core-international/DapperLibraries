using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.LowLevel;

internal partial interface ILowLevelDapperContext
{
    int SaveUsingCommandTextAndConnection<T>(string connectionStringName, T value, string commandText,
        object parameters, string? tableName = null);

    Task<int> SaveUsingCommandTextAndConnectionAsync<T>(string connectionStringName, T value,
        string commandText, object parameters, string? tableName = null);

    int SaveUsingCommandText<T>(T value, string commandText, object parameters, string? tableName = null);

    Task<int> SaveUsingCommandTextAsync<T>(T value, string commandText, object? parameters, 
        string? tableName = null);
}