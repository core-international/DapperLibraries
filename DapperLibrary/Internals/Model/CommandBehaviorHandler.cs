using System;
using System.Collections.Generic;
using System.Data;
using DapperLibrary.DbContexts;
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;

namespace DapperLibrary;

internal class CommandBehaviorHandler : IDisposable, ICommandBehaviorHelper
{
    private object _lockObject= new object();
    internal CommandBehaviorHandler()
    {
        Connections = new Dictionary<string, List<Tuple>>();
    }

    public Dictionary<string, List<Tuple>> Connections { get; set; }

    public static CommandBehaviorHandler Instance { get; } = new();

    public CommandBehavior CommandBehavior { get; set; } = CommandBehavior.CloseConnection;

    public void Dispose()
    {
        lock (_lockObject)
        {
            foreach (var connectionString in Connections.Keys)
            {
                foreach (var tuple in Connections[connectionString!])
                {
                    if (tuple.Item2 != null)
                    {
                        try
                        {
                            tuple.Item1.Close();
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