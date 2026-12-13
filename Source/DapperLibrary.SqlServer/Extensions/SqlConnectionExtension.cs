using System;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.Factory;
#if NET35 || NET40 || NET45
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
using DapperLibrary.SqlServer.DbContexts;

namespace DapperLibrary.SqlServer;

/// <summary>
/// Turns a live SqlConnection into a SqlDapperContext that works through it.
/// </summary>
public static class SqlConnectionExtension
{
    /// <summary>
    /// Builds a SqlDapperContext bound to <paramref name="connection" />, and enlists that connection in the
    /// context's managed connections so every operation runs through it instead of opening a second
    /// connection to the same database.
    /// </summary>
    /// <param name="connection">The connection to work through. It may be open or closed; the
    /// operations open it on demand.</param>
    /// <param name="ownsConnection">Whether disposing the returned context should close and dispose
    /// the connection. Defaults to false: the caller created the connection and keeps using it.</param>
    public static SqlDapperContext? ToDapperContext(this SqlConnection connection, bool ownsConnection = false)
    {
        if (connection == null)
        {
            throw new ArgumentNullException(nameof(connection));
        }

        var context = new SqlDapperContext(new DapperConnectionStringSettings(
            DapperContextFactory.Instance.DefaultConnectionStringToRead,
            connection.ConnectionString,
            typeof(SqlConnection).Namespace));
        context.EnlistConnection(connection, ownsConnection);
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && context != null)
        {
            ((DapperContext)context).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(context.DatabaseModel);
        }

        return context;
    }
}
