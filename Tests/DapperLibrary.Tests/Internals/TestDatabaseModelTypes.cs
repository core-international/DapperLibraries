using DapperLibrary.Model;

namespace DapperLibrary.Tests.Internals;

public class TestDatabaseModelTypes: IDatabaseModelTypes
{
    public string DateTimeOffset { get; set; } = null!;
    public string Image { get; set; } = null!;
    public string Decimal { get; set; } = null!;
    public string Double { get; set; } = null!;
    public string Byte { get; set; } = null!;
    public string UInt16 { get; set; } = null!;
    public string UInt32 { get; set; } = null!;
    public string UInt64 { get; set; } = null!;
    public string SByte { get; set; } = null!;
    public string Single { get; set; } = null!;
    public string Guid { get; set; } = null!;
    public string Variant { get; set; } = null!;
    public string VarChar { get; set; } = null!;
    public string Char { get; set; } = null!;
    public string Binary { get; set; } = null!;
    public string VarBinary { get; set; } = null!;
    public string Text { get; set; } = null!;
    public string DateTime { get; set; } = null!;
    public string Int64 { get; set; } = null!;
    public string Int32 { get; set; } = null!;
    public string Int16 { get; set; } = null!;
    public string Bool { get; set; } = null!;
}