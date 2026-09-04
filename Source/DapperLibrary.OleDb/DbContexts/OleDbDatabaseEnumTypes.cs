using System;
using System.Data.OleDb;
using DapperLibrary.DbContexts;

namespace DapperLibrary.OleDb.DbContexts;

public class OleDbDatabaseEnumTypes : DatabaseEnumTypes
{
    public override Enum? Bool { get; } = OleDbType.Boolean;
    public override Enum? DateTime { get; } = OleDbType.Date;
    public override Enum? DateTimeOffset { get; } = OleDbType.DBTimeStamp;
    public override Enum? Char { get; } = OleDbType.Char;
    public override Enum? VarChar { get; } = OleDbType.VarChar;
    public override Enum? Text { get; } = OleDbType.LongVarChar;
    public override Enum? Binary { get; } = OleDbType.Binary;
    public override Enum? VarBinary { get; } = OleDbType.VarBinary;
    public override Enum? Image { get; } = OleDbType.LongVarBinary;
    public override Enum? Decimal { get; } = OleDbType.Decimal;
    public override Enum? Single { get; } = OleDbType.Single;
    public override Enum? Double { get; } = OleDbType.Double;
    public override Enum? Byte { get; } = OleDbType.UnsignedTinyInt;
    public override Enum? UInt16 { get; } = OleDbType.UnsignedSmallInt;
    public override Enum? UInt32 { get; } = OleDbType.UnsignedInt;
    public override Enum? UInt64 { get; } = OleDbType.UnsignedBigInt;
    public override Enum? Int64 { get; } = OleDbType.BigInt;
    public override Enum? Int32 { get; } = OleDbType.Integer;
    public override Enum? SByte { get; } = OleDbType.TinyInt;
    public override Enum? Int16 { get; } = OleDbType.SmallInt;
    public override Enum? Guid { get; } = OleDbType.Guid;
    public override Enum? Variant { get; } = OleDbType.VarChar;
}