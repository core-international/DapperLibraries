using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace DapperLibrary.BaseTypes;

public static class DataReaderExtension
{
    public static Task CloseAsync(this IDataReader dataReader)
    {
        var taskCompletionSource = new TaskCompletionSource<bool>();
        dataReader.Close();
        taskCompletionSource.SetResult(true);
        return taskCompletionSource.Task;
    }

    public static DataTable? ToDataTable(this DbDataReader? reader)
    {
        var table = new DataTable();
        if (reader != null)
        {
            table.Load(reader);
            reader.CloseDataReader();
        }

        return table;
    }
}