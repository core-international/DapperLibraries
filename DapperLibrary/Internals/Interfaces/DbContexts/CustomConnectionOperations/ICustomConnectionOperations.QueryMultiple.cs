using System.Threading.Tasks;
using SqlMapper = Dapper.SqlMapper;

namespace DapperLibrary.DbContexts.CustomConnectionOperations;

internal partial interface ICustomConnectionOperations
{
    SqlMapper.GridReader? QueryMultiple(string connectionStringName, string? commandText, params object[] values);
    Task<SqlMapper.GridReader> QueryMultipleAsync(string connectionStringName, string? commandText, params object[] values);
}
