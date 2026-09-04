using System.Data.OleDb;
using DapperLibrary.DbContexts;

namespace DapperLibrary.OleDb.DbContexts;

public class OleDbDatabaseModelTypes : DatabaseModelTypes
{
    public override string Int64 { get; } = nameof(OleDbType.BigInt);
    public override string Int32 { get; } = nameof(OleDbType.Integer);
    public override string Int16 { get; } = nameof(OleDbType.SmallInt);
    public override string Bool { get; } = nameof(OleDbType.Boolean);
    public override string Guid { get; } = nameof(OleDbType.Guid);
    public override string Variant { get; } = nameof(OleDbType.Variant);
    public override string DateTime { get; } = nameof(OleDbType.Date);
    public override string DateTimeOffset { get; } = nameof(OleDbType.DBTimeStamp);
    public override string Char { get; } = $"{OleDbType.Char}({{0}})";
    public override string Text { get; } = $"{OleDbType.LongVarChar}";
    public override string Binary { get; }= $"{OleDbType.Binary}({{0}})";
    public override string VarBinary { get; } = $"{OleDbType.VarBinary}({{0}})";
    public override string Image { get; }= $"{OleDbType.LongVarBinary}";
    public override string Decimal { get; } = nameof(OleDbType.Decimal);
    public override string Single { get; } = nameof(OleDbType.Single);
    public override string VarChar { get; } = $"{OleDbType.VarChar}({{0}})";
    public override string Double { get; } = nameof(OleDbType.Double);
    public override string Byte { get; }= nameof(OleDbType.TinyInt);
    public override string UInt16 { get; } = nameof(OleDbType.UnsignedSmallInt);
    public override string UInt32 { get; } = nameof(OleDbType.UnsignedInt);
    public override string UInt64 { get; } = nameof(OleDbType.UnsignedBigInt);
    public override string SByte { get; } = nameof(OleDbType.SmallInt);
}