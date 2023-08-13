using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual int SetData(string? commandText, params object?[] values)
    {
        return SetDataWithConnection(ConnectionStringToRead, commandText, values);
    }

    public virtual Task<int> SetDataAsync(string? commandText, params object?[] values)
    {
        return SetDataWithConnectionAsync(ConnectionStringToRead, commandText, values);
    }
}