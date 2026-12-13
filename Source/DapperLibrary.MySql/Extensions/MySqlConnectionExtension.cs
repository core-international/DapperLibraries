using System;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.Factory;
using MySql.Data.MySqlClient;
using DapperLibrary.MySql.DbContexts;

namespace DapperLibrary.MySql;

/// <summary>
/// Turns a live MySqlConnection into a MySqlDapperContext that works through it.
/// </summary>
public static class MySqlConnectionExtension
{
    /// <summary>
    /// Builds a MySqlDapperContext bound to <paramref name="connection" />, and enlists that connection in the
    /// context's managed connections so every operation runs through it instead of opening a second
    /// connection to the same database.
    /// </summary>
    /// <param name="connection">The connection to work through. It may be open or closed; the
    /// operations open it on demand.</param>
    /// <param name="ownsConnection">Whether disposing the returned context should close and dispose
    /// the connection. Defaults to false: the caller created the connection and keeps using it.</param>
    public static MySqlDapperContext? ToDapperContext(this MySqlConnection connection, bool ownsConnection = false)
    {
        if (connection == null)
        {
            throw new ArgumentNullException(nameof(connection));
        }

        var context = new MySqlDapperContext(new DapperConnectionStringSettings(
            DapperContextFactory.Instance.DefaultConnectionStringToRead,
            connection.ConnectionString,
            typeof(MySqlConnection).Namespace));
        context.EnlistConnection(connection, ownsConnection);
        if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && context != null)
        {
            ((DapperContext)context).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(context.DatabaseModel);
        }

        return context;
    }
}
