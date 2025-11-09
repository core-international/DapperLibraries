using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial interface IDapperOperations
{
    DataSet? GetDataSet(string? commandText, params object?[]? values);
    Task<DataSet?> GetDataSetAsync(string? commandText, params object?[] values);
    DataSet? GetDataSet(string? commandText, CommandType commandType, params object[] values);
    Task<DataSet?> GetDataSetAsync(string? commandText, CommandType commandType, params object[] values);
}