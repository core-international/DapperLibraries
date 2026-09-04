using System;
using System.Data;
using DapperLibrary.Model;

namespace DapperLibrary.Generic.DbContexts;

public class GenericDatabaseEnumTypes: IDatabaseEnumTypes
{
    public virtual Enum? Bool { get; set; } = SqlDbType.Bit;
    public virtual Enum? DateTime { get; set; } = SqlDbType.Date;
    public virtual Enum? DateTimeOffset { get; set; } = SqlDbType.DateTimeOffset;
    public virtual Enum? Char { get; set; } = SqlDbType.NChar;
    public virtual Enum? VarChar { get; set; } = SqlDbType.NVarChar;
    public virtual Enum? Text { get; set; } = SqlDbType.NVarChar;
    public virtual Enum? Binary { get; set; } = SqlDbType.Binary;
    public virtual Enum? VarBinary { get; set; } = SqlDbType.VarBinary;
    public virtual Enum? Image { get; set; } = SqlDbType.Image;
    public virtual Enum? Decimal { get; set; } = SqlDbType.Decimal;
    public virtual Enum? Single { get; set; } = SqlDbType.Real;
    public virtual Enum? Double { get; set; } = SqlDbType.Float;
    public virtual Enum? Byte { get; set; } = SqlDbType.TinyInt;
    public virtual Enum? UInt16 { get; set; } = SqlDbType.SmallInt;
    public virtual Enum? UInt32 { get; set; } = SqlDbType.Int;
    public virtual Enum? UInt64 { get; set; } = SqlDbType.BigInt;
    public virtual Enum? Int64 { get; set; } = SqlDbType.BigInt;
    public virtual Enum? Int32 { get; set; } = SqlDbType.Int;
    public virtual Enum? SByte { get; set; } = SqlDbType.SmallInt;
    public virtual Enum? Int16 { get; set; } = SqlDbType.SmallInt;
    public virtual Enum? Guid { get; set; } = SqlDbType.UniqueIdentifier;
    public virtual Enum? Variant { get; set; } = SqlDbType.Variant;
}