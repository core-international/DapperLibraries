using System;
using DapperLibrary.DbContexts;

namespace DapperLibrary.SQLite.DbContexts;

public class SQLiteDatabaseEnumTypes : DatabaseEnumTypes
{
    public override Enum? Bool { get; } = SQLiteDbType.Bit;
    public override Enum? DateTime { get; } = SQLiteDbType.DateTime;
    public override Enum? DateTimeOffset { get; } = SQLiteDbType.Timestamp;
    public override Enum? Char { get; } = SQLiteDbType.VarChar;
    public override Enum? VarChar { get; } = SQLiteDbType.VarChar;
    public override Enum? Text { get; } = SQLiteDbType.Text;
    public override Enum? Binary { get; } = SQLiteDbType.Binary;
    public override Enum? VarBinary { get; } = SQLiteDbType.VarBinary;
    public override Enum? Image { get; } = SQLiteDbType.Blob;
    public override Enum? Decimal { get; } = SQLiteDbType.Decimal;
    public override Enum? Single { get; } = SQLiteDbType.Float;
    public override Enum? Double { get; } = SQLiteDbType.Double;
    public override Enum? Byte { get; } = SQLiteDbType.Byte;
    public override Enum? UInt16 { get; } = SQLiteDbType.UInt16;
    public override Enum? UInt32 { get; } = SQLiteDbType.UInt32;
    public override Enum? UInt64 { get; } = SQLiteDbType.UInt64;
    public override Enum? Int64 { get; } = SQLiteDbType.Int64;
    public override Enum? Int32 { get; } = SQLiteDbType.Int32;
    public override Enum? SByte { get; } = SQLiteDbType.Int16;
    public override Enum? Int16 { get; } = SQLiteDbType.Int16;
    public override Enum? Guid { get; } = SQLiteDbType.Guid;
    public override Enum? Variant { get; } = SQLiteDbType.Blob;
}