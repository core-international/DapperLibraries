using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
#if NET35 || NET40
using DapperLibrary.Internals.Extensions.Access;
#endif

namespace DapperLibrary.Internals;

internal class DbConnectionUtility
{

    public static Task OpenConnectionAsync(DbConnection connection)
    {
        if (connection.State != ConnectionState.Open)
        {
            return connection.OpenAsync();
        }

        var openConnectionAsync = new Task(() => { });
#pragma warning disable CS0618
        openConnectionAsync.Start();
#pragma warning restore CS0618
        return openConnectionAsync;
    }

}