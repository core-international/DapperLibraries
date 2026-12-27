using System;
using System.Globalization;
using DapperLibrary.Model;
using DapperLibrary.Parameters;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public abstract class DatabaseModel : IDatabaseModel
{
    public ISqlProcessor? SqlProcessor { get; set; }
    public string DumpedCommand { get; set; } = string.Empty;

    public event EventHandler<CommandDumpArgs>? CommandDumped;

    public void AppendDumpedCommand(string value)
    {
        CommandDumped?.Invoke(this, new CommandDumpArgs(value));
        if (!string.IsNullOrEmpty(DumpedCommand) && !string.IsNullOrEmpty(value))
        {
            value = "\n\n" + value;
        }

        DumpedCommand += value;
    }

    public bool DumpCommand { get; set; }

    public abstract string BeginDelimiter { get; }

    public abstract string EndDelimiter { get; }

    public virtual string EndOfBatch { get; } = ";";

    public virtual string EndOfStatement { get; } = ";";

    public abstract string ParameterPrefix { get; }
    public IProgressNotifier? ProgressNotifier { get; set; }

    public virtual string ParameterName { get; } = "PAR";

    public abstract string Max { get; }

    public bool AddIndex { get; set; } = true;

    public bool ConvertNamesToUpperCase { get; set; }

    public virtual string? IdentityInitializer { get; set; } = "identity(int, 1, 1)";

    public virtual Func<DateTime, string>? FormatDatetimeAsString { get; set; } = d => $"'{d.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)}'";

    public ILogger? Logger { get; set; } = null!;

    public abstract IDatabaseModelTypes Types { get; }

    public abstract IDatabaseEnumTypes EnumTypes { get; }

    public IDatabaseModel Clone()
    {
        var valueEventArgs = new ValueEventArgs<IDatabaseModel>();
        OnCreatingClone(valueEventArgs);

        // If the CreatingClone event provided a clone, use it
        if (valueEventArgs.Value != null)
        {
            Cloned?.Invoke(this, EventArgs.Empty);
            return valueEventArgs.Value;
        }

        // Perform a shallow copy using MemberwiseClone to copy the backing fields of auto-properties
        var clone = (IDatabaseModel)this.MemberwiseClone();

        OnCloned(EventArgs.Empty);
        return clone;
    }

    protected virtual void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        CreatingClone?.Invoke(this, valueEventArgs);
    }

    protected void OnCloned(EventArgs eventArgs)
    {
        Cloned?.Invoke(this, eventArgs);
    }

    public event EventHandler<ValueEventArgs<IDatabaseModel>>? CreatingClone;
    
    public event EventHandler? Cloned;
}