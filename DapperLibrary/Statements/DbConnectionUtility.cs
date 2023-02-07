using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Internals.Extensions;

#if NET35 || NET40
using DapperLibrary.Statements;
#endif

namespace DapperLibrary.Statements;

public class DbConnectionUtility
{

    public static Task OpenConnectionAsync(DbConnection connection)
    {
        if (connection.State != ConnectionState.Open)
        {
            return connection.OpenAsyncInternal();
        }

       return TaskEx.CompletedTask;
    }

    public static void OpenConnection(DbConnection connection)
    {
        if (connection.State != ConnectionState.Open)
        {
            connection.Open();
        }
    }

}