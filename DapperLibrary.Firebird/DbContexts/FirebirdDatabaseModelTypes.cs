using DapperLibrary.DbContexts;

namespace DapperLibrary.Firebird.DbContexts;

public class FirebirdDatabaseModelTypes : DatabaseModelTypes
{
    public override string Int64 { get; } = "BIGINT";
    public override string Int32 { get; } = "INTEGER";
    public override string Int16 { get; } = "SMALLINT";
    public override string Bool { get; } = "SMALLINT";
    public override string Guid { get; } = "CHAR(16) CHARACTER SET OCTETS";
    public override string Variant { get; } = "BLOB SUB_TYPE 0";
    public override string DateTime { get; } = "TIMESTAMP";
    public override string DateTimeOffset { get; } = "TIMESTAMP";
    public override string Char { get; } = "CHAR({0})";
    public override string Text { get; } = "BLOB SUB_TYPE TEXT";
    public override string Binary { get; } = "BLOB SUB_TYPE 0";
    public override string VarBinary { get; } = "BLOB SUB_TYPE 0";
    public override string Image { get; } = "BLOB SUB_TYPE 0";
    public override string Decimal { get; } = "DECIMAL";
    public override string Single { get; } = "FLOAT";
    public override string VarChar { get; } = "VARCHAR({0})";
    public override string Double { get; } = "DOUBLE PRECISION";
    public override string Byte { get; } = "SMALLINT";
    public override string UInt16 { get; } = "SMALLINT";
    public override string UInt32 { get; } = "INTEGER";
    public override string UInt64 { get; } = "BIGINT";
    public override string SByte { get; } = "SMALLINT";
}