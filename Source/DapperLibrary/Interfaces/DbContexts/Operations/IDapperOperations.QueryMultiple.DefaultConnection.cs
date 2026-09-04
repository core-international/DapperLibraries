using System.Threading.Tasks;
using SqlMapper = Dapper.SqlMapper;

namespace DapperLibrary.DbContexts;

public partial interface IDapperOperations
{
    SqlMapper.GridReader? QueryMultiple(string? commandText, params object[] values);
    Task<SqlMapper.GridReader> QueryMultipleAsync(string? commandText, params object[] values);
}
