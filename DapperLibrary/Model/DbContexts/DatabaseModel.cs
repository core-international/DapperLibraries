using System;
using DapperLibrary.Model;

namespace DapperLibrary.DbContexts;

public class DatabaseModel : IDatabaseModel
{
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

    public string BeginDelimiter { get; set; } = "[";

    public string EndDelimiter { get; set; } = "]";

    public string EndOfStatement { get; set; } = "GO";

    public string ParameterPrefix { get; set; } = "@";

    public string ParameterName { get; set; } = "Par";

    public bool AddIndex { get; set; } = true;

    public string DecimalType { get; set; } = "decimal(18, 6)";

    public string TinyInt { get; set; } = "tinyint";

    public string DoubleType { get; set; } = "double";

    public string SingleType { get; set; } = " single";

    public string UniqueIdentifier { get; set; } = " uniqueidentifier";

    public string VarCharType { get; set; } = "nvarchar({0})";

    public string CharType { get; set; } = "nchar({0})";

    public string VarBinary { get; set; } = "varbinary({0})";

    public string TextType { get; set; } = "nvarchar(MAX)";

    public string DateTimeType { get; set; } = "datetime";

    public string BigIntType { get; set; } = "bigint";

    public string IntType { get; set; } = "int";

    public string SmallIntType { get; set; } = "smallint";

    public string BitType { get; set; } = "bit";

    public string Max { get; set; } = "MAX";
    
    public bool ConvertNamesToUpperCase { get; set; }
    
    public string? IdentityInitializer { get; set; }

    public string GuidType { get; set; } = "uniqueidentifier";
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
}