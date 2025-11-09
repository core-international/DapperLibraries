using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    DataSet? GetDataSet(string connectionStringName, string? commandText, ILogger? logger,
        params object?[] values);
    Task<DataSet?> GetDataSetAsync(string connectionStringName,
        string? commandText, params object?[] values);
    DataSet? GetDataSet(string connectionStringName, string? commandText,
        CommandType commandType, params object?[] values);
    Task<DataSet?> GetDataSetAsync(string connectionStringName,
        string? commandText, CommandType commandType, params object?[] values);
}