using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial interface IDapperContext
{
    int Save<T>(T value, string? tableName = null, ILogger? logger = null);

    Task<int> SaveAsync<T>(T value, string? tableName = null, ILogger? logger = null);

    int SaveWithConnection<T>(string connectionStringName, T value, string? tableName = null, ILogger? logger = null);

    Task<int> SaveWithConnectionAsync<T>(string connectionStringName, T value, string? tableName = null,
        ILogger? logger = null);
}