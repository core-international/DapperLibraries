using System;
using System.Collections.Generic;
using System.Data;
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
            foreach (var connectionString in Connections.Keys)
            {
                foreach (var tuple in Connections[connectionString!])
                {
                    if (tuple.DataReader != null)
                    {
                        try
                        {
                            tuple.Connection.Close();
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e);
                        }
                    }
                }
            }
            Connections.Clear();
        }
    }
}