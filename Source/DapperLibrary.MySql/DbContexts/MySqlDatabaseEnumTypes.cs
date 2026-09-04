using System;
using DapperLibrary.DbContexts;
using MySql.Data.MySqlClient;

namespace DapperLibrary.MySql.DbContexts;

public class MySqlDatabaseEnumTypes : DatabaseEnumTypes
{
    public override Enum? Bool { get; } = MySqlDbType.Bit;
    public override Enum? DateTime { get; } = MySqlDbType.Date;
    public override Enum? DateTimeOffset { get; } = MySqlDbType.Timestamp;
    public override Enum? Char { get; } = MySqlDbType.VarChar;
    public override Enum? VarChar { get; } = MySqlDbType.VarChar;
    public override Enum? Text { get; } = MySqlDbType.Text;
    public override Enum? Binary { get; } = MySqlDbType.Binary;
    public override Enum? VarBinary { get; } = MySqlDbType.VarBinary;
    public override Enum? Image { get; } = MySqlDbType.LongBlob;
    public override Enum? Decimal { get; } = MySqlDbType.Decimal;
    public override Enum? Single { get; } = MySqlDbType.Float;
    public override Enum? Double { get; } = MySqlDbType.Double;
    public override Enum? Byte { get; } = MySqlDbType.UByte;
    public override Enum? UInt16 { get; } = MySqlDbType.UInt16;
    public override Enum? UInt32 { get; } = MySqlDbType.UInt32;
    public override Enum? UInt64 { get; } = MySqlDbType.UInt64;
    public override Enum? Int64 { get; } = MySqlDbType.Int64;
    public override Enum? Int32 { get; } = MySqlDbType.Int32;
    public override Enum? SByte { get; } = MySqlDbType.Int16;
    public override Enum? Int16 { get; } = MySqlDbType.Int16;
    public override Enum? Guid { get; } = MySqlDbType.Binary;
    public override Enum? Variant { get; } = MySqlDbType.JSON;
}