using System.Threading.Tasks;
using DapperLibrary.DbContexts;
#if NETSTANDARD || NET45 || NET461 || NET40 || NET5_0 || NET6_0 || NET7_0
#endif

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SetExtension
{
    public static int SetData(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.SetDataWithConnection(dapperContext.ConnectionStringToRead,
            commandText, values);
    }

    public static Task<int> SetDataAsync(this DapperContext dapperContext,
        string commandText, params object[] values)
    {
        return dapperContext.SetDataWithConnectionAsync(dapperContext.ConnectionStringToRead,
            commandText, values);
    }
}