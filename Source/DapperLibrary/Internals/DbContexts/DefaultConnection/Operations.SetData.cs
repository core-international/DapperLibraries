using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

internal partial class Operations
{
    public virtual int SetData(string? commandText, params object?[] values)
    {
        return dapperContext.ConnectionOperations.SetData(dapperContext.ConnectionStringToRead, commandText, CommandType.Text, values);
    }

    public virtual Task<int> SetDataAsync(string? commandText, params object?[] values)
    {
        return dapperContext.ConnectionOperations.SetDataAsync(dapperContext.ConnectionStringToRead, commandText, CommandType.Text, values);
    }
    public virtual int SetData(string? commandText, CommandType commandType, params object?[] values)
    {
        return dapperContext.ConnectionOperations.SetData(dapperContext.ConnectionStringToRead, commandText, commandType, values);
    }

    public virtual Task<int> SetDataAsync(string? commandText, CommandType commandType, 
        params object?[] values)
    {
        return dapperContext.ConnectionOperations.SetDataAsync(dapperContext.ConnectionStringToRead, commandText, commandType, values);
    }
}