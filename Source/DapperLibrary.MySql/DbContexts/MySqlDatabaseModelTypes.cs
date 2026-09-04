using DapperLibrary.DbContexts;

namespace DapperLibrary.MySql.DbContexts;

public class MySqlDatabaseModelTypes : DatabaseModelTypes
{
    public override string Int64 { get; } = "BIGINT";
    public override string Int32 { get; } = "INT";
    public override string Int16 { get; } = "TINYINT";
    public override string Bool { get; } = "BIT";
    public override string Guid { get; } = "BINARY(16)";
    public override string Variant { get; } = "JSON";
    public override string DateTime { get; } = "DATETIME";
    public override string DateTimeOffset { get; } = "DATETIME";
    public override string Char { get; } = "CHAR({0})";
    public override string Text { get; } = "TEXT";
    public override string Binary { get; } = "BINARY({0})";
    public override string VarBinary { get; } = "VARBINARY({0})";
    public override string Image { get; } = "LONGBLOB";
    public override string Decimal { get; } = "DECIMAL";
    public override string Single { get; } = "FLOAT";
    public override string VarChar { get; } = "VARCHAR({0})";
    public override string Double { get; } = "DOUBLE";
    public override string Byte { get; } = "TINYINT";
    public override string UInt16 { get; } = "TINYINT";
    public override string UInt32 { get; } = "INT";
    public override string UInt64 { get; } = "BIGINT";
    public override string SByte { get; } = "TINYINT";
}