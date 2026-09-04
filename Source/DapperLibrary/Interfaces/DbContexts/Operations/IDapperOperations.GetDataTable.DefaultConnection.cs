using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial interface IDapperOperations
{
    DataTable? GetDataTable(string? commandText, params object?[] values);
    Task<DataTable?> GetDataTableAsync(string? commandText, params object?[] values);
    DataTable? GetDataTable(string? commandText, CommandType commandType, params object[] values);
    Task<DataTable?> GetDataTableAsync(string? commandText, CommandType commandType, params object[] values);
}