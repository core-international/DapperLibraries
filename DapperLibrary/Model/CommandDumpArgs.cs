using System;

namespace DapperLibrary.Model
{
    public class CommandDumpArgs : EventArgs
    {
        public CommandDumpArgs(string commandText)
        {
            CommandText = commandText;
        }

        public string CommandText { get; }
    }
}
