using System;
using System.Data.Common;

namespace DapperLibrary.Model;

public class DbCommandEventArgs : EventArgs
{
    public DbCommandEventArgs(DbCommand command)
    {
        Command = command;
    }

    public DbCommand Command { get; set; }
}