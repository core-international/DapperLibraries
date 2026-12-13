using System;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.Factory;
using FirebirdSql.Data.FirebirdClient;
using DapperLibrary.Firebird.DbContexts;

namespace DapperLibrary.Firebird;

/// <summary>
/// Turns a live FbConnection into a FirebirdDapperContext that works through it.
/// </summary>
public static class FbConnectionExtension
{
    /// <summary>
    /// Builds a FirebirdDapperContext bound to <paramref name="connection" />, and enlists that connection in the
    /// context's managed connections so every operation runs through it instead of opening a second
    /// connection to the same database.
    /// </summary>
    /// <param name="connection">The connection to work through. It may be open or closed; the
    /// operations open it on demand.</param>
    /// <param name="ownsConnection">Whether disposing the returned context should close and dispose
    /// the connection. Defaults to false: the caller created the connection and keeps using it.</param>
    public static FirebirdDapperContext? ToDapperContext(this FbConnection connection, bool ownsConnection = false)
    {
        if (connection == null)
        {
            throw new ArgumentNullException(nameof(connection));
        }

        var context = new FirebirdDapperContext(new DapperConnectionStringSettings(
            DapperContextFactory.Instance.DefaultConnectionStringToRead,
            connection.ConnectionString,
            typeof(FbConnection).Namespace));
        context.EnlistConnection(connection, ownsConnection);
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && context != null)
        {
            ((DapperContext)context).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(context.DatabaseModel);
        }

        return context;
    }
}
