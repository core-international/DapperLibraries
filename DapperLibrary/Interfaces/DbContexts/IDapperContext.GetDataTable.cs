using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public partial interface IDapperContext
{
    DataTable? GetDataTable(string? commandText, params object[] values);
    Task<DataTable?> GetDataTableAsync(string? commandText, params object[] values);
    DataTable? GetDataTableWithConnection(string connectionStringName, string? commandText, ILogger? logger,
        params object[] values);
    Task<DataTable?> GetDataTableWithConnectionAsync(string connectionStringName,
        string? commandText, params object[] values);
    Task<DataTable?> GetDataTableWithConnectionAsync(string connectionStringName,
        string? commandText, ILogger? logger, params object[] values);
    DataTable? GetDataTable(string? commandText, CommandType commandType, params object[] values);
    Task<DataTable?> GetDataTableAsync(string? commandText, CommandType commandType, params object[] values);
    DataTable? GetDataTableWithConnection(string connectionStringName, string? commandText, CommandType commandType, ILogger? logger,
        params object[] values);
    Task<DataTable?> GetDataTableWithConnectionAsync(string connectionStringName,
        string? commandText, CommandType commandType, params object[] values);
    Task<DataTable?> GetDataTableWithConnectionAsync(string connectionStringName,
        string? commandText, CommandType commandType, ILogger? logger, params object[] values);
}