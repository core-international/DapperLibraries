using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public static partial class LoadDataTableFromSelectExtension
{
    extension(IDapperContext context)
    {
        public DataTable? LoadDataTableFromSelect(string? select, params object?[] values)
        {
            return context[context.ConnectionStringToRead].LoadDataTableFromSelect(select, values);
        }

        public Task<DataTable?> LoadDataTableFromSelectAsync(string? select, params object?[] values)
        {
            return context[context.ConnectionStringToRead].LoadDataTableFromSelectAsync(select, values);
        }
    }
}