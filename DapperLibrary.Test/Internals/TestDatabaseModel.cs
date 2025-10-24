using DapperLibrary.Model;

namespace DapperLibrary.Test.Internals;

internal class TestDatabaseModel : IDatabaseModel
{
    public event EventHandler<CommandDumpArgs>? CommandDumped;
    public bool DumpCommand { get; set; }
    public string DumpedCommand { get; set; }
    public string BeginDelimiter { get; set; }
    public string EndDelimiter { get; set; }
    public string EndOfStatement { get; set; }
    public string ParameterName { get; set; }
    public string ParameterPrefix { get; set; } = "@";
    public bool AddIndex { get; set; }
    public string DecimalType { get; set; }
    public string TinyInt { get; set; }
    public string DoubleType { get; set; }
    public string SingleType { get; set; }
    public string UniqueIdentifier { get; set; }
    public string VarCharType { get; set; }
    public string CharType { get; set; }
    public string VarBinary { get; set; }
    public string TextType { get; set; }
    public string DateTimeType { get; set; }
    public string BigIntType { get; set; }
    public string IntType { get; set; }
    public string SmallIntType { get; set; }
    public string BitType { get; set; }
    public string Max { get; set; }
    public bool ConvertNamesToUpperCase { get; set; }
    public string? IdentityInitializer { get; set; }
    public string GuidType { get; set; }
    public Enum? BoolType { get; set; }
    public Enum? DateType { get; set; }
    public string? DateTimeOffsetType { get; set; }
    public Enum? DateTimeOffsetEnum { get; set; }
    public Enum? ShortType { get; set; }
    public Enum? VariantType { get; set; }
    public Enum? TinyIntType { get; set; }
    public Enum? StringType { get; set; }
    public Enum? SingleTypeEnum { get; set; }
    public Enum? LongType { get; set; }
    public Enum? IntTypeEnum { get; set; }
    public Enum? FixedStringType { get; set; }
    public Enum? DoubleTypeEnum { get; set; }
    public Enum? DecimalTypeEnum { get; set; }
    public Func<DateTime, string>? FormatDatetimeAsString { get; set; }
    public void AppendDumpedCommand(string value)
    {
        throw new NotImplementedException();
    }
}