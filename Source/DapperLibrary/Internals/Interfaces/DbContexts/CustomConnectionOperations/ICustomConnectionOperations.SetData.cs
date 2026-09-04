using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    int SetData(string connectionStringName, string? commandText, params object?[] values);
    Task<int> SetDataAsync(string connectionStringName, string? commandText, 
        params object?[] values);
    int SetData(string connectionStringName, string? commandText, CommandType commandType, 
        params object?[] values);
    Task<int> SetDataAsync(string connectionStringName, string? commandText, 
        CommandType commandType, params object?[] values);
}