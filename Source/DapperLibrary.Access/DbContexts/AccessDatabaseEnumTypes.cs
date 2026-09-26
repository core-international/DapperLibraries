using System;
using Access.Data.AccessClient;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Access.DbContexts;

public class AccessDatabaseEnumTypes : DatabaseEnumTypes
{
    public override Enum? Bool { get; } = AccessDbType.Boolean;
    public override Enum? DateTime { get; } = AccessDbType.DateTime;
    public override Enum? DateTimeOffset { get; } = AccessDbType.DateTime;
    public override Enum? Char { get; } = AccessDbType.Text;
    public override Enum? VarChar { get; } = AccessDbType.Text;
    public override Enum? Text { get; } = AccessDbType.Memo;
    public override Enum? Binary { get; } = AccessDbType.Binary;
    public override Enum? VarBinary { get; } = AccessDbType.OleObject;
    public override Enum? Image { get; } = AccessDbType.OleObject;
    public override Enum? Decimal { get; } = AccessDbType.Decimal;
    public override Enum? Single { get; } = AccessDbType.Single;
    public override Enum? Double { get; } = AccessDbType.Double;
    public override Enum? Byte { get; } = AccessDbType.Byte;
    public override Enum? UInt16 { get; } = AccessDbType.Long;
    public override Enum? UInt32 { get; } = AccessDbType.Decimal;
    public override Enum? UInt64 { get; } = AccessDbType.Decimal;
    public override Enum? Int64 { get; } = AccessDbType.BigInt;
    public override Enum? Int32 { get; } = AccessDbType.Long;
    public override Enum? SByte { get; } = AccessDbType.Short;
    public override Enum? Int16 { get; } = AccessDbType.Short;
    public override Enum? Guid { get; } = AccessDbType.Guid;
    public override Enum? Variant { get; } = null;
}
