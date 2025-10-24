using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public partial interface IDapperContext
{
    public int SetData(string? commandText, params object?[] values);
    Task<int> SetDataAsync(string? commandText, params object?[] values);
    int SetDataWithConnection(string connectionStringName, string? commandText, params object?[] values);
    Task<int> SetDataWithConnectionAsync(string connectionStringName, string? commandText, params object?[] values);
    public int SetData(string? commandText, CommandType commandType, params object?[] values);
    Task<int> SetDataAsync(string? commandText, CommandType commandType, params object?[] values);
    int SetDataWithConnection(string connectionStringName, string? commandText, CommandType commandType, params object?[] values);
    Task<int> SetDataWithConnectionAsync(string connectionStringName, string? commandText, CommandType commandType, params object?[] values);
}