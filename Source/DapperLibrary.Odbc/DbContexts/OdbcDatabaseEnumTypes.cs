using System;
using System.Data.Odbc;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Odbc.DbContexts;

public class OdbcDatabaseEnumTypes : DatabaseEnumTypes
{
    public override Enum? Bool { get; } = OdbcType.Bit;
    public override Enum? DateTime { get; } = OdbcType.Date;
    public override Enum? DateTimeOffset { get; } = OdbcType.Timestamp;
    public override Enum? Char { get; } = OdbcType.Char;
    public override Enum? VarChar { get; } = OdbcType.VarChar;
    public override Enum? Text { get; } = OdbcType.VarChar;
    public override Enum? Binary { get; } = OdbcType.Binary;
    public override Enum? VarBinary { get; } = OdbcType.VarBinary;
    public override Enum? Image { get; } = OdbcType.VarBinary;
    public override Enum? Decimal { get; } = OdbcType.Decimal;
    public override Enum? Single { get; } = OdbcType.Real;
    public override Enum? Double { get; } = OdbcType.Double;
    public override Enum? Byte { get; } = OdbcType.TinyInt;
    public override Enum? UInt16 { get; } = OdbcType.SmallInt;
    public override Enum? UInt32 { get; } = OdbcType.Int;
    public override Enum? UInt64 { get; } = OdbcType.BigInt;
    public override Enum? Int64 { get; } = OdbcType.BigInt;
    public override Enum? Int32 { get; } = OdbcType.Int;
    public override Enum? SByte { get; } = OdbcType.TinyInt;
    public override Enum? Int16 { get; } = OdbcType.SmallInt;
    public override Enum? Guid { get; } = OdbcType.UniqueIdentifier;
    public override Enum? Variant { get; } = OdbcType.VarChar;
}