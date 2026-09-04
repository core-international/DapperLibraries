using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    DbDataReader? GetDataReader(string connectionStringName, string? commandText, 
        params object?[] values);
    Task<DbDataReader?> GetDataReaderAsync(string connectionStringName, string? commandText,
        params object?[] values);
    DbDataReader? GetDataReader(string connectionStringName, CommandBehavior commandBehavior, string? commandText,
        CommandType commandType, params object?[] values);
    Task<DbDataReader?> GetDataReaderAsync(string connectionStringName, CommandBehavior commandBehavior,
        string? commandText,
        CommandType commandType, params object?[]? values);
}