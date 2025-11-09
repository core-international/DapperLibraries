using DapperLibrary.DbContexts;

namespace DapperLibrary.Oracle.DbContexts;

public class OracleDatabaseModelTypes : DatabaseModelTypes
{
    // Oracle type strings
    public override string Guid { get; } = "RAW(16)";
    public override string Variant { get; } = "BLOB";
    public override string DateTimeOffset { get; } = "TIMESTAMP WITH TIME ZONE";
    public override string Image { get; } = "BLOB";
    public override string Decimal { get; } = "NUMBER";
    public override string Double { get; } = "BINARY_DOUBLE";
    public override string Byte { get; } = "NUMBER(3)";
    public override string UInt16 { get; } = "NUMBER(5)";
    public override string UInt32 { get; } = "NUMBER(10)";
    public override string UInt64 { get; } = "NUMBER(19)";
    public override string SByte { get; } = "NUMBER(5)";
    public override string Single { get; } = "BINARY_FLOAT";
    public override string VarChar { get; } = "VARCHAR2({0})";
    public override string Char { get; } = "CHAR({0})";
    public override string Binary { get; } = "RAW({0})";
    public override string VarBinary { get; } = "RAW({0})";
    public override string Text { get; } = "CLOB";
    public override string DateTime { get; } = "DATE";
    public override string Int64 { get; } = "NUMBER(19)";
    public override string Int32 { get; } = "NUMBER(10)";
    public override string Int16 { get; } = "NUMBER(5)";
    public override string Bool { get; } = "NUMBER(1)";
}