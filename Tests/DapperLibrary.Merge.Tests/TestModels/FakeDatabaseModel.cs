using DapperLibrary.Model;
using DapperLibrary.Parameters;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Merge.Tests.TestModels;

internal class FakeDatabaseModel : IDatabaseModel
{
    public string Max { get; set; } = "XMAX";
    public event EventHandler<CommandDumpArgs>? CommandDumped;
    public bool DumpCommand { get; set; }
    public ISqlProcessor? SqlProcessor { get; set; }
    public string DumpedCommand { get; set; } = null!;
    public string BeginDelimiter { get; set; } = null!;
    public string EndDelimiter { get; set; } = null!;
    public string EndOfBatch { get; set; } = null!;
    public string EndOfStatement { get; set; } = null!;
    public ILogger? Logger { get; set; }
    public string ParameterName { get; set; } = null!;
    public string ParameterPrefix { get; set; } = null!;
    public IProgressNotifier? ProgressNotifier { get; set; }
    public bool AddIndex { get; set; }
    public bool ConvertNamesToUpperCase { get; set; }
    public string? IdentityInitializer { get; set; }
    public Func<DateTime, string>? FormatDatetimeAsString { get; set; }

    public void AppendDumpedCommand(string value)
    {
        throw new NotImplementedException();
    }

    public IDatabaseModelTypes Types { get; } = new FakeTypes();
    public IDatabaseEnumTypes EnumTypes { get; } = new FakeEnumTypes();
    public IDatabaseModel Clone()
    {
        return this;
    }

    public event EventHandler<ValueEventArgs<IDatabaseModel>>? CreatingClone;
    public event EventHandler? Cloned;
}