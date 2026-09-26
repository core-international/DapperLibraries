using System;
using DapperLibrary.DbContexts;
using Paradox.Data.ParadoxClient;

namespace DapperLibrary.Paradox.DbContexts;

public class ParadoxDatabaseEnumTypes : DatabaseEnumTypes
{
    public override Enum? Bool { get; } = ParadoxDbType.Logical;
    public override Enum? DateTime { get; } = ParadoxDbType.Timestamp;
    public override Enum? DateTimeOffset { get; } = ParadoxDbType.Timestamp;
    public override Enum? Char { get; } = ParadoxDbType.Alpha;
    public override Enum? VarChar { get; } = ParadoxDbType.Alpha;
    public override Enum? Text { get; } = ParadoxDbType.Memo;
    public override Enum? Binary { get; } = ParadoxDbType.Bytes;
    public override Enum? VarBinary { get; } = ParadoxDbType.Bytes;
    public override Enum? Image { get; } = ParadoxDbType.Binary;
    public override Enum? Decimal { get; } = ParadoxDbType.Bcd;
    public override Enum? Single { get; } = ParadoxDbType.Number;
    public override Enum? Double { get; } = ParadoxDbType.Number;
    public override Enum? Byte { get; } = ParadoxDbType.Short;
    public override Enum? UInt16 { get; } = ParadoxDbType.Long;
    public override Enum? UInt32 { get; } = ParadoxDbType.Bcd;
    public override Enum? UInt64 { get; } = ParadoxDbType.Bcd;
    public override Enum? Int64 { get; } = ParadoxDbType.Bcd;
    public override Enum? Int32 { get; } = ParadoxDbType.Long;
    public override Enum? SByte { get; } = ParadoxDbType.Short;
    public override Enum? Int16 { get; } = ParadoxDbType.Short;
    public override Enum? Guid { get; } = ParadoxDbType.Alpha;
    public override Enum? Variant { get; } = null;
}
