using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Tasks;

#if NET35 || NET40
using DapperLibrary.Statements;
#endif

namespace DapperLibrary.Statements;

public class DbConnectionUtility
{

    public static Task OpenConnectionAsync(DbConnection connection, IRunner? dapperTask)
    {
        if (connection.State == ConnectionState.Open)
        {
            var taskCompletionSource = new TaskCompletionSource<string>();
            taskCompletionSource.SetResult(string.Empty);
            return taskCompletionSource.Task;
        }
        return connection.OpenAsyncInternal(dapperTask);
    }

    public static void OpenConnection(DbConnection connection)
    {
        if (connection.State != ConnectionState.Open)
        {
            connection.Open();
        }
    }

}