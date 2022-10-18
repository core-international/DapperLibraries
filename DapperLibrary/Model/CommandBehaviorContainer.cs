using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using DapperLibrary.Interfaces;
#if NET35
using Tuple = DapperLibrary.Model.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;
#else
using Tuple = System.Tuple<System.Data.Common.DbConnection, System.Data.Common.DbDataReader?>;
#endif

namespace DapperLibrary.Model;

/// <summary>
///     CommandBehaviorContainer class.
/// </summary>
public class CommandBehaviorContainer : IDisposable, ICommandBehaviorContainer
{
    /// <summary>
    ///     Prevents a default instance of the <see cref="CommandBehaviorContainer" /> class from being created.
    /// </summary>
    internal CommandBehaviorContainer()
    {
        Connections = new Dictionary<string, List<Tuple>>();
    }

    public Dictionary<string, List<Tuple>> Connections { get; }

    /// <summary>
    ///     Gets the instance.
    /// </summary>
    /// <value>
    ///     The instance.
    /// </value>
    public static CommandBehaviorContainer Instance { get; } = new();

    /// <summary>
    ///     Gets or sets the command behavior.
    /// </summary>
    /// <value>
    ///     The command behavior.
    /// </value>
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