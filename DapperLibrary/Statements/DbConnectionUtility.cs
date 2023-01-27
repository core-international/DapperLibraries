using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Extensions.Data.Access;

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
            return connection.OpenAsync();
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