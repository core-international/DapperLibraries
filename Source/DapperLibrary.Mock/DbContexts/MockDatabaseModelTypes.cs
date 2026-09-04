using System.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Mock.DbContexts;

public class MockDatabaseModelTypes : DatabaseModelTypes
{
    public override string Int64 { get; } = nameof(SqlDbType.BigInt);
    public override string Int32 { get; } = nameof(SqlDbType.Int);
    public override string Int16 { get; } = nameof(SqlDbType.TinyInt);
    public override string Bool { get; } = nameof(SqlDbType.Bit);
    public override string Guid { get; } = nameof(SqlDbType.UniqueIdentifier);
    public override string Variant { get; } = nameof(SqlDbType.Variant);
    public override string DateTime { get; } = nameof(SqlDbType.DateTime);
    public override string DateTimeOffset { get; }= nameof(SqlDbType.DateTimeOffset);
    public override string Char { get; } = $"{SqlDbType.NChar}({{0}})";
    public override string Text { get; } = $"{SqlDbType.NVarChar}(MAX)";
    public override string Binary { get; }= $"{SqlDbType.Binary}({{0}})";
    public override string VarBinary { get; } = $"{SqlDbType.VarBinary}({{0}})";
    public override string Image { get; }= nameof(SqlDbType.Image);
    public override string Decimal { get; } = nameof(SqlDbType.Decimal);
    public override string Single { get; } = nameof(SqlDbType.Real);
    public override string VarChar { get; } = $"{SqlDbType.NVarChar}({{0}})";
    public override string Double { get; } = nameof(SqlDbType.Float);
    public override string Byte { get; }= nameof(SqlDbType.TinyInt);
    public override string UInt16 { get; }= nameof(SqlDbType.SmallInt);
    public override string UInt32 { get; }= nameof(SqlDbType.Int);
    public override string UInt64 { get; }= nameof(SqlDbType.BigInt);
    public override string SByte { get; }= nameof(SqlDbType.TinyInt);
}