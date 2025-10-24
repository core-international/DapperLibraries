using System;

namespace DapperLibrary.Model;

public interface IDatabaseModel
{
    event EventHandler<CommandDumpArgs>? CommandDumped;
    bool DumpCommand { get; set; }
    string DumpedCommand { get; set; }
    string BeginDelimiter { get; set; }
    string EndDelimiter { get; set; }
    string EndOfStatement { get; set; }
    string ParameterName { get; set; }
    string ParameterPrefix { get; set; }
    bool AddIndex { get; set; }
    string DecimalType { get; set; }
    string TinyInt { get; set; }
    string DoubleType { get; set; }
    string SingleType { get; set; }
    string UniqueIdentifier { get; set; }
    string VarCharType { get; set; }
    string CharType { get; set; }
    string VarBinary { get; set; }
    string TextType { get; set; }
    string DateTimeType { get; set; }
    string BigIntType { get; set; }
    string IntType { get; set; }
    string SmallIntType { get; set; }
    string BitType { get; set; }
    string Max { get; set; }
    bool ConvertNamesToUpperCase { get; set; }
    string? IdentityInitializer { get; set; }
    string GuidType { get; set; }
    Enum? BoolType { get; set; }
    Enum? DateType { get; set; }
    string? DateTimeOffsetType { get; set; }
    Enum? DateTimeOffsetEnum { get; set; }
    Enum? ShortType { get; set; }
    Enum? VariantType { get; set; }
    Enum? TinyIntType { get; set; }
    Enum? StringType { get; set; }
    Enum? SingleTypeEnum { get; set; }
    Enum? LongType { get; set; }
    Enum? IntTypeEnum { get; set; }
    Enum? FixedStringType { get; set; }
    Enum? DoubleTypeEnum { get; set; }
    Enum? DecimalTypeEnum { get; set; }
    Func<DateTime, string>? FormatDatetimeAsString { get; set; }
    void AppendDumpedCommand(string value);
}