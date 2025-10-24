using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial interface IDapperContext
{
    int Delete<T>(T value, string? tableName = null, ILogger? logger = null);

    Task<int> DeleteAsync<T>(T value, string? tableName = null, ILogger? logger = null);

    int DeleteWithConnection<T>(string connectionStringName, T value, string? tableName = null, ILogger? logger = null);

    Task<int> DeleteWithConnectionAsync<T>(string connectionStringName, T value, string? tableName = null,
        ILogger? logger = null);
}