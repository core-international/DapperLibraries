using DapperLibrary.Data.Statements;
using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary.DbContexts;

public static partial class LoadDataTableExtension

{
    extension(IDapperContext context)
    {
        public DataTable? LoadDataTable(DataTable dataTable, string where = "1=1", params object?[] values)
        {
            return context[context.ConnectionStringToRead].LoadDataTable(dataTable, where, values);
        }

        public Task<DataTable?> LoadDataTableAsync(DataTable dataTable, string where = "1=1", params object?[] values)
        {
            return context[context.ConnectionStringToRead].LoadDataTableAsync(dataTable, where, values);
        }
    }
}