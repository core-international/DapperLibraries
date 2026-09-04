using System;

namespace DapperLibrary.Model;

public interface IDatabaseEnumTypes
{
    Enum? Bool { get; }
    Enum? DateTime { get; }
    Enum? DateTimeOffset { get; }
    Enum? Char { get; }
    Enum? VarChar { get; }
    Enum? Text { get; }
    Enum? Binary { get; }
    Enum? VarBinary { get; }
    Enum? Image { get; }
    Enum? Decimal { get; }
    Enum? Single { get; }
    Enum? Double { get; }
    Enum? Byte { get; }
    Enum? UInt16 { get; }
    Enum? UInt32 { get; }
    Enum? UInt64 { get; }
    Enum? SByte { get; }
    Enum? Int16 { get; }
    Enum? Int32 { get; }
    Enum? Int64 { get; }
    Enum? Guid { get; }
    Enum? Variant { get; }
}