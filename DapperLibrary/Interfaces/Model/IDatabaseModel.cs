using DapperLibrary.Parameters;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;
using System;

namespace DapperLibrary.Model;

public interface IDatabaseModel: IClonable<IDatabaseModel>
{
    event EventHandler<CommandDumpArgs>? CommandDumped;
    bool DumpCommand { get; set; }
    ISqlProcessor? SqlProcessor { get; set; }
    string DumpedCommand { get; set; }
    string BeginDelimiter { get; }
    string EndDelimiter { get; }
    string EndOfBatch { get; }
    string EndOfStatement { get; }
    ILogger? Logger { get; set; }
    string ParameterName { get; }
    string ParameterPrefix { get; }
    IProgressNotifier? ProgressNotifier { get; set; }
    bool AddIndex { get; set; }
    bool ConvertNamesToUpperCase { get; set; }
    string? IdentityInitializer { get; set; }
    string Max { get; }
    Func<DateTime, string>? FormatDatetimeAsString { get; set; }
    void AppendDumpedCommand(string value);
    public IDatabaseModelTypes Types { get; }
    public IDatabaseEnumTypes EnumTypes { get; }
}