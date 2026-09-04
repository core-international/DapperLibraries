using DapperLibrary.DbContexts;

namespace DapperLibrary.Postgres.DbContexts;

public class PostgresDatabaseModelTypes : DatabaseModelTypes
{
    public override string Guid { get; } = "uuid";
    public override string Variant { get; } = "jsonb";
    public override string DateTimeOffset { get; } = "timestamptz";
    public override string Image { get; } = "bytea";
    public override string Decimal { get; } = "numeric";
    public override string Double { get; } = "double precision";
    public override string Byte { get; } = "smallint";
    public override string UInt16 { get; } = "smallint";
    public override string UInt32 { get; } = "integer";
    public override string UInt64 { get; } = "bigint";
    public override string SByte { get; } = "smallint";
    public override string Single { get; } = "real";
    public override string VarChar { get; } = "varchar({0})";
    public override string Char { get; } = "char({0})";
    public override string Binary { get; } = "bytea";
    public override string VarBinary { get; } = "bytea";
    public override string Text { get; } = "text";
    public override string DateTime { get; } = "timestamp";
    public override string Int64 { get; } = "bigint";
    public override string Int32 { get; } = "integer";
    public override string Int16 { get; } = "smallint";
    public override string Bool { get; } = "boolean";
}