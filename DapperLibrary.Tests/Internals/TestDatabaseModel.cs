#pragma warning disable CS0067

using DapperLibrary.Factory;
using DapperLibrary.Model;
using DapperLibrary.Parameters;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.

namespace DapperLibrary.Tests.Internals;

internal class TestDatabaseModel : IDatabaseModel
{
    public event EventHandler<CommandDumpArgs>? CommandDumped;
    public bool DumpCommand { get; set; }
    public ISqlProcessor? SqlProcessor { get; set; }
    public string DumpedCommand { get; set; } = null;
    public string BeginDelimiter { get; set; } = null;
    public string EndDelimiter { get; set; } = null;
    public string EndOfBatch { get; set; } = null;
    public string EndOfStatement { get; set; } = null;
    public ILogger? Logger { get; set; } = ((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger();
    public string ParameterName { get; set; } = null;
    public string ParameterPrefix { get; set; } = "@";
    public IProgressNotifier? ProgressNotifier { get; set; }
    public bool AddIndex { get; set; }
    public string Max { get; set; } = null;
    public bool ConvertNamesToUpperCase { get; set; }
    public string? IdentityInitializer { get; set; }
    public Func<DateTime, string>? FormatDatetimeAsString { get; set; }

    public void AppendDumpedCommand(string value)
    {
        throw new NotImplementedException();
    }
    public IDatabaseModelTypes Types { get; } = new TestDatabaseModelTypes();
    public IDatabaseEnumTypes EnumTypes { get; } = new TestDatabaseEnumTypes();
    public IDatabaseModel Clone()
    {
        return this;
    }

    public event EventHandler<ValueEventArgs<IDatabaseModel>>? CreatingClone;
    public event EventHandler? Cloned;
}