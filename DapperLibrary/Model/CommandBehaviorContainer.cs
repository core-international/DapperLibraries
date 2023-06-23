using System;
using System.Collections.Generic;
using System.Data;
using DapperLibrary.Interfaces;
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;

namespace DapperLibrary.Model;

public class CommandBehaviorContainer : IDisposable, ICommandBehaviorContainer
{
    internal CommandBehaviorContainer()
    {
        Connections = new Dictionary<string, List<Tuple>>();
    }

    public Dictionary<string, List<Tuple>> Connections { get; }

    public static CommandBehaviorContainer Instance { get; } = new();

    public CommandBehavior CommandBehavior { get; set; } = CommandBehavior.CloseConnection;

    public void Dispose()
    {
        lock (Connections)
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