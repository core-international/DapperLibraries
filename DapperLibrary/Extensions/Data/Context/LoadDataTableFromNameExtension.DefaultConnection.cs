using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class LoadDataTableFromNameExtension
{
    public static (DataTable, string) LoadDataTableFromName(this DapperContext context,
        string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        return LoadDataTableFromNameWithConnection(context, context.ConnectionStringToRead,
            tableName, asInserted, where, values);
    }

    public static (DataTable, string) LoadDataTableFromName(this DapperContext context, string tableName,
        string where = "1=1", params object[] values)
    {
        return LoadDataTableFromNameWithConnection(context, context.ConnectionStringToRead, tableName, false, where,
            values);
    }

    public static Task<(DataTable, string)> LoadDataTableFromNameAsync(this DapperContext context,
        string tableName,
        bool asInserted = false, string where = "1=1", params object[] values)
    {
        return LoadDataTableFromNameWithConnectionAsync(context, context.ConnectionStringToRead,
            tableName, asInserted, where, values);
    }

    public static async Task<(DataTable, string)> LoadDataTableFromNameAsync(this DapperContext context, string tableName,
        string where = "1=1", params object[] values)
    {
        return await LoadDataTableFromNameWithConnectionAsync(context, context.ConnectionStringToRead, tableName, false,
            where, values);
    }
}