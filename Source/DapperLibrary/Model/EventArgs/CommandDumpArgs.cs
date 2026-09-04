using System;

namespace DapperLibrary;

public class CommandDumpArgs : EventArgs
{
    public CommandDumpArgs(string commandText)
    {
        CommandText = commandText;
    }

    public string CommandText { get; }
}