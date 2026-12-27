using System;
using System.Globalization;
using DapperLibrary.Model;
using DapperLibrary.Parameters;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Generic.DbContexts;

public class GenericDatabaseModel : IDatabaseModel
{
    public event EventHandler<CommandDumpArgs>? CommandDumped;

    public bool DumpCommand { get; set; }
        
    public ISqlProcessor? SqlProcessor { get; set; }

    public string DumpedCommand { get; set; } = string.Empty;
        
    public virtual string BeginDelimiter { get; set; } = "[";

    public virtual string EndDelimiter { get; set; } = "]";

    public virtual string EndOfBatch { get; set; } = ";";
    public string EndOfStatement { get; set; } = ";";

    public ILogger? Logger { get; set; }

    public virtual string ParameterPrefix { get; set; } = "@";
    public IProgressNotifier? ProgressNotifier { get; set; }

    public bool AddIndex { get; set; } = true;
        
    public bool ConvertNamesToUpperCase { get; set; }
        
    public string? IdentityInitializer { get; set; } = "identity(int, 1, 1)";

    public virtual string ParameterName { get; set; } = "Par";

    public virtual string Max { get; set; } = "MAX";

    public virtual Func<DateTime, string>? FormatDatetimeAsString { get; set; }= d=> $"'{d.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)}'";

    public void AppendDumpedCommand(string value)
    {
        CommandDumped?.Invoke(this, new CommandDumpArgs(value));
        if (!string.IsNullOrEmpty(DumpedCommand) && !string.IsNullOrEmpty(value))
        {
            value = "\n\n" + value;
        }

        DumpedCommand += value;
    }

    IDatabaseModelTypes IDatabaseModel.Types { get; } = new GenericDatabaseModelTypes();

    IDatabaseEnumTypes IDatabaseModel.EnumTypes { get; } = new GenericDatabaseEnumTypes();

    public virtual GenericDatabaseModelTypes Types { get; set; } = new GenericDatabaseModelTypes();

    public virtual GenericDatabaseEnumTypes EnumTypes { get; set; } = new GenericDatabaseEnumTypes();
    protected virtual void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = new GenericDatabaseModel();
        CreatingClone?.Invoke(this, valueEventArgs);
    }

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

    protected virtual void OnCloned(EventArgs eventArgs)
    {
        Cloned?.Invoke(this, eventArgs);
    }

    public event EventHandler<ValueEventArgs<IDatabaseModel>>? CreatingClone;
    public event EventHandler? Cloned;
}