using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class LoadDataTableFromSelectExtension
{
    public static DataTable LoadDataTableFromSelect(this DapperContext context, string select,
        params object[] values)
    {
        return context.LoadDataTableFromSelectWithConnection(context.ConnectionStringToRead, select, values);
    }

    public static Task<DataTable> LoadDataTableFromSelectAsync(this DapperContext context, string select,
        params object[] values)
    {
        return context.LoadDataTableFromSelectWithConnectionAsync(context.ConnectionStringToRead, select, values);
    }
}