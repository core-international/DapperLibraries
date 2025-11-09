using System;
using DapperLibrary.DbContexts;
using Oracle.ManagedDataAccess.Client;

namespace DapperLibrary.Oracle.DbContexts;

public class OracleDatabaseEnumTypes : DatabaseEnumTypes
{
    public override Enum? Bool { get; } = OracleDbType.Boolean;
    public override Enum? DateTime { get; } = OracleDbType.Date;
    public override Enum? DateTimeOffset { get; } = OracleDbType.TimeStampTZ;
    public override Enum? Char { get; } = OracleDbType.NChar;
    public override Enum? VarChar { get; } = OracleDbType.NVarchar2;
    public override Enum? Text { get; } = OracleDbType.NClob;
    public override Enum? Binary { get; } = OracleDbType.Raw;
    public override Enum? VarBinary { get; } = OracleDbType.Raw;
    public override Enum? Image { get; } = OracleDbType.Blob;
    public override Enum? Decimal { get; } = OracleDbType.Decimal;
    public override Enum? Single { get; } = OracleDbType.BinaryFloat;
    public override Enum? Double { get; } = OracleDbType.BinaryDouble;
    public override Enum? Byte { get; } = OracleDbType.Byte;
    public override Enum? UInt16 { get; } = OracleDbType.Int16;
    public override Enum? UInt32 { get; } = OracleDbType.Int32;
    public override Enum? UInt64 { get; } = OracleDbType.Int64;
    public override Enum? Int64 { get; } = OracleDbType.Int64;
    public override Enum? Int32 { get; } = OracleDbType.Int32;
    public override Enum? SByte { get; } = OracleDbType.Int16;
    public override Enum? Int16 { get; } = OracleDbType.Int16;
    public override Enum? Guid { get; } = OracleDbType.Raw;
    public override Enum? Variant { get; } = OracleDbType.Blob;
}