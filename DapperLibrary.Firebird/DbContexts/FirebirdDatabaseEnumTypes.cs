using System;
using DapperLibrary.DbContexts;
using FirebirdSql.Data.FirebirdClient;

namespace DapperLibrary.Firebird.DbContexts;

public class FirebirdDatabaseEnumTypes : DatabaseEnumTypes
{
    public override Enum? Bool { get; } = FbDbType.Boolean;
    public override Enum? DateTime { get; } = FbDbType.Date;
    public override Enum? DateTimeOffset { get; } = FbDbType.TimeStamp;
    public override Enum? Char { get; } = FbDbType.Char;
    public override Enum? VarChar { get; } = FbDbType.VarChar;
    public override Enum? Text { get; } = null;
    public override Enum? Binary { get; } = null;
    public override Enum? VarBinary { get; } = null;
    public override Enum? Image { get; } = null;
    public override Enum? Decimal { get; } = FbDbType.Decimal;
    public override Enum? Single { get; } = FbDbType.Float;
    public override Enum? Double { get; } = FbDbType.Double;
    public override Enum? Byte { get; } = FbDbType.SmallInt;
    public override Enum? UInt16 { get; } = FbDbType.SmallInt;
    public override Enum? UInt32 { get; } = FbDbType.Integer;
    public override Enum? UInt64 { get; } = FbDbType.BigInt;
    public override Enum? Int64 { get; } = FbDbType.BigInt;
    public override Enum? Int32 { get; } = FbDbType.Integer;
    public override Enum? SByte { get; } = FbDbType.SmallInt;
    public override Enum? Int16 { get; } = FbDbType.SmallInt;
    public override Enum? Guid { get; } = FbDbType.Guid;
    public override Enum? Variant { get; } = null;
}