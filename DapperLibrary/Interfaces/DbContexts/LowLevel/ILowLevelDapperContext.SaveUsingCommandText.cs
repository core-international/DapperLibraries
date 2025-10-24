using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts.LowLevel;

public partial interface ILowLevelDapperContext
{
    int SaveUsingCommandTextAndConnection<T>(string connectionStringName, T value, string commandText,
        object parameters, string? tableName = null, ILogger? logger = null);

    Task<int> SaveUsingCommandTextAndConnectionAsync<T>(string connectionStringName, T value,
        string commandText, object parameters, string? tableName = null, ILogger? logger = null);

    int SaveUsingCommandText<T>(T value, string commandText, object parameters, string? tableName = null,
        ILogger? logger = null);

    Task<int> SaveUsingCommandTextAsync<T>(T value, string commandText, object? parameters, string? tableName = null,
        ILogger? logger = null);
}