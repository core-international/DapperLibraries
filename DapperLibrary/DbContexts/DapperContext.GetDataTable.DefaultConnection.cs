using System.Data;
using System.Threading.Tasks;
using DapperLibrary.BaseTypes;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual DataTable? GetDataTable(string? commandText, params object?[] values)
    {
        using var dataReader =
            GetDataReaderWithConnection(ConnectionStringToRead, commandText, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    public virtual async Task<DataTable?> GetDataTableAsync(string? commandText, params object?[] values)
    {
        using var dataReader =
            await GetDataReaderWithConnectionAsync(ConnectionStringToRead, commandText, values);

        var dataTable = dataReader?.ToDataTable();
        return dataTable;

    }
}