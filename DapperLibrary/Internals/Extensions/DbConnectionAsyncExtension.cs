using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Tasks;

namespace DapperLibrary;

internal static class DbConnectionAsyncExtension
{

    extension(DbConnection connection)
    {
        public Task OpenConnectionAsync(IRunner? dapperTask)
        {
            if (connection.State == ConnectionState.Open)
            {
                var taskCompletionSource = new TaskCompletionSource<string>();
                taskCompletionSource.SetResult(string.Empty);
                return taskCompletionSource.Task;
            }
            return connection.OpenAsyncInternal(dapperTask);
        }

        public void OpenConnection()
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
        }
    }
}