using DapperLibrary.DbContexts;

namespace DapperLibrary.SQLite.DbContexts;

public class SQLiteDatabaseModelTypes : DatabaseModelTypes
{
    public override string Guid { get; } = "TEXT";
    public override string Variant { get; } = "BLOB";
    public override string DateTimeOffset { get; } = "DATETIME";
    public override string Image { get; } = "BLOB";
    public override string Decimal { get; } = "REAL";
    public override string Double { get; } = "REAL";
    public override string Byte { get; } = "INTEGER";
    public override string UInt16 { get; } = "INTEGER";
    public override string UInt32 { get; } = "INTEGER";
    public override string UInt64 { get; } = "INTEGER";
    public override string SByte { get; } = "INTEGER";
    public override string Single { get; } = "REAL";
    public override string VarChar { get; } = "VARCHAR({0})";
    public override string Char { get; } = "CHAR({0})";
    public override string Binary { get; } = "BLOB";
    public override string VarBinary { get; } = "BLOB";
    public override string Text { get; } = "TEXT";
    public override string DateTime { get; } = "DATETIME";
    public override string Int64 { get; } = "INTEGER";
    public override string Int32 { get; } = "INTEGER";
    public override string Int16 { get; } = "INTEGER";
    public override string Bool { get; } = "INTEGER";
}