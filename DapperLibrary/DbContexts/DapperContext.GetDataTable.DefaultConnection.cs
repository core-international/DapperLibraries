using System.Data;
using System.Threading.Tasks;
using DapperLibrary.BaseTypes;

namespace DapperLibrary.DbContexts;

public partial class DapperContext
{
    public virtual DataTable? GetDataTable(string? commandText, params object[] values)
    {
        using var dataReader =
            GetDataReaderWithConnection(ConnectionStringToRead, commandText, CommandType.Text, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    public virtual async Task<DataTable?> GetDataTableAsync(string? commandText, params object[] values)
    {
        using var dataReader =
            await GetDataReaderWithConnectionAsync(ConnectionStringToRead, commandText, CommandType.Text, values);

        var dataTable = dataReader?.ToDataTable();
        return dataTable;

    }
    public virtual DataTable? GetDataTable(string? commandText, CommandType commandType, params object[] values)
    {
        using var dataReader =
            GetDataReaderWithConnection(ConnectionStringToRead, commandText, commandType, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    public virtual async Task<DataTable?> GetDataTableAsync(string? commandText, CommandType commandType,
        params object[] values)
    {
        using var dataReader =
            await GetDataReaderWithConnectionAsync(ConnectionStringToRead, commandText, commandType, values);

        var dataTable = dataReader?.ToDataTable();
        return dataTable;

    }
}