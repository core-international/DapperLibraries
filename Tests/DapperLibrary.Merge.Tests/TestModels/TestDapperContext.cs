using DapperLibrary.Configuration;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using DapperLibrary.Parameters;
using DapperLibrary.Progress;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace DapperLibrary.Merge.Tests.TestModels;

public class TestDapperContext: DapperContext
{
    public TestDapperContext() : base(Substitute.For<IProviderFactory>(), new DapperConfigurationManager(null))
    {
        Initialize();
    }

    private void Initialize()
    {
        var databaseModel = new TestDatabaseModel();
        Factory.DatabaseModel.Returns(databaseModel);
    }
}

internal class TestDatabaseModel : IDatabaseModel
{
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
    public string Max { get; set; } = null!;
    public Func<DateTime, string>? FormatDatetimeAsString { get; set; }
    public void AppendDumpedCommand(string value)
    {
    }

    public IDatabaseModelTypes Types { get; set; } = new TestDatabaseModelTypes();
    public IDatabaseEnumTypes EnumTypes { get; set; }= new TestDatabaseEnumTypes();
    public IDatabaseModel Clone()
    {
        return this;
    }

    public event EventHandler<ValueEventArgs<IDatabaseModel>>? CreatingClone;
    public event EventHandler? Cloned;
}

internal class TestDatabaseEnumTypes : IDatabaseEnumTypes
{
    public Enum? Bool { get; set; }
    public Enum? DateTime { get; set; }
    public Enum? DateTimeOffset { get; set; }
    public Enum? Char { get; set; }
    public Enum? VarChar { get; set; }
    public Enum? Text { get; set; }
    public Enum? Binary { get; set; }
    public Enum? VarBinary { get; set; }
    public Enum? Image { get; set; }
    public Enum? Decimal { get; set; }
    public Enum? Single { get; set; }
    public Enum? Double { get; set; }
    public Enum? Byte { get; set; }
    public Enum? UInt16 { get; set; }
    public Enum? UInt32 { get; set; }
    public Enum? UInt64 { get; set; }
    public Enum? Int64 { get; set; }
    public Enum? Int32 { get; set; }
    public Enum? SByte { get; set; }
    public Enum? Int16 { get; set; }
    public Enum? Guid { get; set; }
    public Enum? Variant { get; set; }
}

internal class TestDatabaseModelTypes : IDatabaseModelTypes
{
    public string Int64 { get; set; } = null!;
    public string Int32 { get; set; } = null!;
    public string Int16 { get; set; } = null!;
    public string Bool { get; set; } = null!;
    public string Guid { get; set; } = null!;
    public string Variant { get; set; } = null!;
    public string DateTime { get; set; } = null!;
    public string DateTimeOffset { get; set; } = null!;
    public string Char { get; set; } = null!;   
    public string Text { get; set; } = null!;
    public string Binary { get; set; } = null!;
    public string VarBinary { get; set; } = null!;
    public string Image { get; set; } = null!;
    public string Decimal { get; set; } = null!;
    public string Single { get; set; } = null!;
    public string VarChar { get; set; } = null!;
    public string Double { get; set; } = null!;
    public string Byte { get; set; } = null!;
    public string UInt16 { get; set; } = null!;
    public string UInt32 { get; set; } = null!;
    public string UInt64 { get; set; } = null!;
    public string SByte { get; set; } = null!;
}