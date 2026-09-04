using System.Data.Common;
using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public partial interface IDapperOperations
{
    DbDataReader? GetDataReader(string? commandText, params object?[] values);
    Task<DbDataReader?> GetDataReaderAsync(string? commandText, params object?[] values);
    DbDataReader? GetDataReader(string? commandText, CommandType commandType, params object?[] values);
    Task<DbDataReader?> GetDataReaderAsync(string? commandText, CommandType commandType,
        params object?[] values);
}