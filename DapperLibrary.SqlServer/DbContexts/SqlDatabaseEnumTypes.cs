using DapperLibrary.DbContexts;
using System;
using System.Data;

namespace DapperLibrary.SqlServer.DbContexts;

public class SqlDatabaseEnumTypes: DatabaseEnumTypes
{
    public override Enum? Bool { get; } = SqlDbType.Bit;
    public override Enum? DateTime { get; } = SqlDbType.Date;
    public override Enum? DateTimeOffset { get; } = SqlDbType.DateTimeOffset;
    public override Enum? Char { get; } = SqlDbType.NChar;
    public override Enum? VarChar { get; } = SqlDbType.NVarChar;
    public override Enum? Text { get; } = SqlDbType.NVarChar;
    public override Enum? Binary { get; } = SqlDbType.Binary;
    public override Enum? VarBinary { get; } = SqlDbType.VarBinary;
    public override Enum? Image { get; } = SqlDbType.Image;
    public override Enum? Decimal { get; } = SqlDbType.Decimal;
    public override Enum? Single { get; } = SqlDbType.Real;
    public override Enum? Double { get; } = SqlDbType.Float;
    public override Enum? Byte { get; } = SqlDbType.TinyInt;
    public override Enum? UInt16 { get; } = SqlDbType.SmallInt;
    public override Enum? UInt32 { get; } = SqlDbType.Int;
    public override Enum? UInt64 { get; } = SqlDbType.BigInt;
    public override Enum? Int64 { get; } = SqlDbType.BigInt;
    public override Enum? Int32 { get; } = SqlDbType.Int;
    public override Enum? SByte { get; } = SqlDbType.SmallInt;
    public override Enum? Int16 { get; } = SqlDbType.SmallInt;
    public override Enum? Guid { get; } = SqlDbType.UniqueIdentifier;
    public override Enum? Variant { get; } = SqlDbType.Variant;
}