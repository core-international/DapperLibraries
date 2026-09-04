using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    DataTable? GetDataTable(string connectionStringName, string? commandText, ILogger? logger,
        params object?[] values);
    Task<DataTable?> GetDataTableAsync(string connectionStringName,
        string? commandText, params object?[] values);
    DataTable? GetDataTable(string connectionStringName, string? commandText,
        CommandType commandType, params object?[] values);
    Task<DataTable?> GetDataTableAsync(string connectionStringName,
        string? commandText, CommandType commandType, params object?[] values);
}