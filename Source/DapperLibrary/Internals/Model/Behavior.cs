using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using DapperLibrary.DbContexts;

namespace DapperLibrary;

internal class Behavior : IDisposable, ICommandBehaviorHelper
{
    private readonly object _lockObject= new();
    internal Behavior()
    {
        Connections = new Dictionary<string, List<ConnectionWithDataReader>>();
    }

    public Dictionary<string, List<ConnectionWithDataReader>> Connections { get; set; }

    public static Behavior Instance { get; } = new();

    public CommandBehavior CommandBehavior { get; set; } = CommandBehavior.CloseConnection;

    public bool KeepOpen { get; set; }

    public void Dispose()
    {
        lock (_lockObject)
        {
            foreach (var connectionsByName in Connections.Values)
            {
                foreach (var tuple in connectionsByName)
                {
                    // Every tracked connection is released, not just the ones that still hold a
                    // reader. Connections opened for plain commands are stored with a null reader,
                    // so the previous DataReader != null guard leaked the common case: the
                    // connection stayed checked out of the pool and Connections.Clear() below
                    // dropped the only handle to it.
                    //
                    // A borrowed connection is the exception: the caller opened it, handed it to
                    // the context to work through, and goes on using it afterwards. It is dropped
                    // from the tracking list without being closed.
                    if (!tuple.OwnsConnection)
                    {
                        continue;
                    }

                    CloseAndDispose(tuple);
                }
            }

            Connections.Clear();
        }
    }

    private static void CloseAndDispose(ConnectionWithDataReader tuple)
    {
        try
        {
            tuple.DataReader?.Dispose();
        }
        catch (Exception e)
        {
            LogSuppressed(e, "disposing the data reader");
        }

        try
        {
            tuple.Connection.Close();
        }
        catch (Exception e)
        {
            LogSuppressed(e, "closing the connection");
        }

        try
        {
            // Close() returns the connection to the pool; Dispose() is still required to release
            // the provider's own unmanaged state.
            tuple.Connection.Dispose();
        }
        catch (Exception e)
        {
            LogSuppressed(e, "disposing the connection");
        }
    }

    private static void LogSuppressed(Exception exception, string operation)
    {
        // Dispose must not throw, but the failure should not vanish into Console.WriteLine either.
        try
        {
            LoggerFactoryContainer.Instance.LoggerFactory.GetLogger()?.Log(
                DiagnosticLevel.Warning, exception,
                $"Ignored a failure while {operation} during DapperContext disposal.",
                nameof(Behavior));
        }
        catch
        {
            // A logger that itself fails must not prevent the remaining connections from closing.
        }
    }
}
