using DapperLibrary.DbContexts;

namespace DapperLibrary.Access.DbContexts;

/// <remarks>
/// <c>BIGINT</c> (Large Number) needs an Access 2016+ <c>.accdb</c>; a <c>.mdb</c> has no 64-bit integer.
/// Unsigned 32/64-bit values go to an exact DECIMAL because Access integers are signed.
/// </remarks>
public class AccessDatabaseModelTypes : DatabaseModelTypes
{
    public override string Int64 { get; } = "BIGINT";
    public override string Int32 { get; } = "INTEGER";
    public override string Int16 { get; } = "SMALLINT";
    public override string Bool { get; } = "BIT";
    public override string Guid { get; } = "GUID";
    public override string Variant { get; } = "LONGBINARY";
    public override string DateTime { get; } = "DATETIME";
    public override string DateTimeOffset { get; } = "DATETIME";
    public override string Char { get; } = "CHAR({0})";
    public override string Text { get; } = "LONGTEXT";
    public override string Binary { get; } = "BINARY({0})";

    /// <summary>
    /// ACE treats <c>VARBINARY(n)</c> as a synonym of the fixed-length <c>BINARY(n)</c> and zero-pads
    /// values to <c>n</c>; only the OLE Object column keeps a byte array's own length.
    /// </summary>
    public override string VarBinary { get; } = "LONGBINARY";
    public override string Image { get; } = "LONGBINARY";
    public override string Decimal { get; } = "DECIMAL";
    public override string Single { get; } = "REAL";
    public override string VarChar { get; } = "VARCHAR({0})";
    public override string Double { get; } = "DOUBLE";
    public override string Byte { get; } = "BYTE";
    public override string UInt16 { get; } = "INTEGER";
    public override string UInt32 { get; } = "DECIMAL(10,0)";
    public override string UInt64 { get; } = "DECIMAL(20,0)";
    public override string SByte { get; } = "SMALLINT";
}
