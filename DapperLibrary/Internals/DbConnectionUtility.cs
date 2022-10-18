using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using DapperLibrary.Extensions.Data.Access;

namespace DapperLibrary.Internals;

internal class DbConnectionUtility
{
    public static Task OpenConnectionAsync(DbConnection connection)
    {
        if (connection.State != ConnectionState.Open)
        {
            var sqlConnection = connection;
            sqlConnection.StateChange += SqlConnection_StateChange;
            return connection.OpenAsync();
        }

        var openConnectionAsync = new Task(() => { });
#pragma warning disable CS0618
        openConnectionAsync.Start();
#pragma warning restore CS0618
        return openConnectionAsync;
    }

    private static void SqlConnection_StateChange(object sender, StateChangeEventArgs e)
    {
    }
}