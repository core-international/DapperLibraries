using DapperLibrary.DbContexts;

namespace DapperLibrary.Paradox.DbContexts;

/// <remarks>
/// Paradox has no 64-bit integer: 64-bit values go to an exact BCD rather than to NUMBER, a double
/// that loses precision past 2^53. Alpha and Bytes fields hold at most 255 characters/bytes.
/// </remarks>
public class ParadoxDatabaseModelTypes : DatabaseModelTypes
{
    public override string Int64 { get; } = "DECIMAL(19,0)";
    public override string Int32 { get; } = "INTEGER";
    public override string Int16 { get; } = "SMALLINT";
    public override string Bool { get; } = "LOGICAL";
    public override string Guid { get; } = "CHAR(36)";
    public override string Variant { get; } = "BLOB";
    public override string DateTime { get; } = "TIMESTAMP";
    public override string DateTimeOffset { get; } = "TIMESTAMP";
    public override string Char { get; } = "CHAR({0})";
    public override string Text { get; } = "MEMO";
    public override string Binary { get; } = "BYTES({0})";
    public override string VarBinary { get; } = "BYTES({0})";
    public override string Image { get; } = "BLOB";
    public override string Decimal { get; } = "DECIMAL";
    public override string Single { get; } = "NUMBER";
    public override string VarChar { get; } = "VARCHAR({0})";
    public override string Double { get; } = "NUMBER";
    public override string Byte { get; } = "SMALLINT";
    public override string UInt16 { get; } = "INTEGER";
    public override string UInt32 { get; } = "DECIMAL(10,0)";
    public override string UInt64 { get; } = "DECIMAL(20,0)";
    public override string SByte { get; } = "SMALLINT";
}
