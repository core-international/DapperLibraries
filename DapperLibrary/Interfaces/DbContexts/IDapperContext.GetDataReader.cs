using System.Data.Common;
using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public partial interface IDapperContext
{
    DbDataReader? GetDataReader(string? commandText, params object?[] values);
    Task<DbDataReader?> GetDataReaderAsync(string? commandText, params object?[] values);
    DbDataReader? GetDataReader(CommandBehavior behavior, string? commandText, params object?[] values);
    Task<DbDataReader?> GetDataReaderAsync(CommandBehavior behavior, string? commandText, params object?[] values);
    DbDataReader? GetDataReaderWithConnection(string connectionStringName, string? commandText, params object?[] values);
    Task<DbDataReader?> GetDataReaderWithConnectionAsync(string connectionStringName, string? commandText,
        params object?[] values);
}