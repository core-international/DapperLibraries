using DapperLibrary.DbContexts;

namespace DapperLibrary.Isam.DbContexts;

/// <remarks>
/// The type names are the Jet engine's; what a file can hold is the format's. dBASE and FoxPro have one
/// numeric field type, so BYTE/SMALLINT/INTEGER/BIGINT all land in an <c>N</c> field wide enough for their
/// range and read back as a Long; GUID becomes a 36-character <c>C</c> field; only a FoxPro table can hold
/// Date/Time Extended. Unsigned 32/64-bit values go to an exact DECIMAL because Jet integers are signed.
/// </remarks>
public class IsamDatabaseModelTypes : DatabaseModelTypes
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
    /// The engine treats <c>VARBINARY(n)</c> as a synonym of the fixed-length <c>BINARY(n)</c>; only the
    /// OLE Object column keeps a byte array's own length.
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
