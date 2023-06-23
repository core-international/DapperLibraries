using System.Data;

namespace DapperLibrary.SQLite.DbContexts;

public enum SQLiteDbType
{
    Binary = DbType.Binary,

    Bit = DbType.Boolean,

    Blob = DbType.Object,

    Byte = DbType.Byte,

    Date = DbType.Date,

    DateTime = DbType.DateTime,

    Decimal = DbType.Decimal,

    Double = DbType.Double,

    Enum = DbType.Int32,

    Float = DbType.Single,

    Geometry = DbType.Object,

    Guid = DbType.Guid,

    Int16 = DbType.Int16,

    Int24 = DbType.Int16,

    Int32 = DbType.Int32,

    Int64 = DbType.Int64,

    LongBlob = DbType.Object,

    LongText = DbType.String,

    MediumBlob = DbType.Object,

    MediumText = DbType.String,

    Newdate = DbType.DateTime,

    NewDecimal = DbType.Decimal,

    Set = DbType.Int32,

    String = DbType.String,

    Text = DbType.String,

    Time = DbType.Time,

    Timestamp = DbType.DateTimeOffset,

    TinyBlob = DbType.Object,

    TinyText = DbType.String,

    UByte = DbType.UInt16,

    UInt16 = DbType.UInt16,

    UInt24 = DbType.UInt16,

    UInt32 = DbType.UInt32,

    UInt64 = DbType.UInt64,

    VarBinary = DbType.Object,

    VarChar = DbType.String,

    VarString = DbType.String,

    Year = DbType.Int32
}