using System.Data.Odbc;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Odbc.DbContexts;

public class OleDbDatabaseModelTypes : DatabaseModelTypes
{
    public override string Int64 { get; } = nameof(OdbcType.BigInt);
    public override string Int32 { get; } = nameof(OdbcType.Int);
    public override string Int16 { get; } = nameof(OdbcType.SmallInt);
    public override string Bool { get; } = nameof(OdbcType.Bit);
    public override string Guid { get; } = nameof(OdbcType.UniqueIdentifier);
    public override string Variant { get; } = nameof(OdbcType.VarBinary);
    public override string DateTime { get; } = nameof(OdbcType.Date);
    public override string DateTimeOffset { get; } = nameof(OdbcType.Timestamp);
    public override string Char { get; } = $"{OdbcType.Char}({{0}})";
    public override string Text { get; } = $"{OdbcType.VarChar}";
    public override string Binary { get; }= $"{OdbcType.Binary}({{0}})";
    public override string VarBinary { get; } = $"{OdbcType.VarBinary}({{0}})";
    public override string Image { get; }= $"{OdbcType.VarBinary}";
    public override string Decimal { get; } = nameof(OdbcType.Decimal);
    public override string Single { get; } = nameof(OdbcType.Real);
    public override string VarChar { get; } = $"{OdbcType.VarChar}({{0}})";
    public override string Double { get; } = nameof(OdbcType.Double);
    public override string Byte { get; }= nameof(OdbcType.TinyInt);
    public override string UInt16 { get; } = nameof(OdbcType.SmallInt);
    public override string UInt32 { get; } = nameof(OdbcType.Int);
    public override string UInt64 { get; } = nameof(OdbcType.BigInt);
    public override string SByte { get; } = nameof(OdbcType.SmallInt);
}