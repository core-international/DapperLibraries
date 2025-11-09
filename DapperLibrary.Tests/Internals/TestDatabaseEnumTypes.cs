using DapperLibrary.Model;

namespace DapperLibrary.Tests.Internals;

public class TestDatabaseEnumTypes : IDatabaseEnumTypes
{
    public Enum? Bool { get; set; }
    public Enum? DateTime { get; set; }
    public Enum? DateTimeOffset { get; set; }
    public Enum? Guid { get; set; }
    public Enum? Variant { get; set; }
    public Enum? SByte { get; set; }
    public Enum? Int16 { get; set; }
    public Enum? VarChar { get; set; }
    public Enum? Text { get; set; }
    public Enum? Binary { get; set; }
    public Enum? VarBinary { get; set; }
    public Enum? Image { get; set; }
    public Enum? Single { get; set; }
    public Enum? Int64 { get; set; }
    public Enum? Int32 { get; set; }
    public Enum? Char { get; set; }
    public Enum? Double { get; set; }
    public Enum? Byte { get; set; }
    public Enum? UInt16 { get; set; }
    public Enum? UInt32 { get; set; }
    public Enum? UInt64 { get; set; }
    public Enum? Decimal { get; set; }
}