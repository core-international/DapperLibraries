using System.Data;
using DapperLibrary.Model;

namespace DapperLibrary.Merge.Tests.TestModels;

public class FakeEnumTypes : IDatabaseEnumTypes
{
    public Enum? DateTimeOffset { get; set; } = SqlDbType.DateTimeOffset;
    public Enum? Bool { get; set; } = SqlDbType.Bit;
    public Enum? DateTime { get; set; } = SqlDbType.DateTime;
    public Enum? Image { get; set; } = SqlDbType.Image;
    public Enum? Decimal { get; set; } = SqlDbType.Decimal;
    public Enum? Double { get; set; } = SqlDbType.Float;
    public Enum? Byte { get; set; } = SqlDbType.TinyInt;
    public Enum? UInt16 { get; set; }= SqlDbType.SmallInt;
    public Enum? UInt32 { get; set; }= SqlDbType.Int;
    public Enum? UInt64 { get; set; }= SqlDbType.BigInt;
    public Enum? SByte { get; set; }= SqlDbType.SmallInt;
    public Enum? Char { get; set; } = SqlDbType.Char;
    public Enum? Int32 { get; set; } = SqlDbType.Int;
    public Enum? Int64 { get; set; } = SqlDbType.BigInt;
    public Enum? Guid { get; set; } = SqlDbType.UniqueIdentifier;
    public Enum? Int16 { get; set; } = SqlDbType.SmallInt;
    public Enum? Single { get; set; } = SqlDbType.Real;
    public Enum? VarChar { get; set; } = SqlDbType.VarChar;
    public Enum? Text { get; set; } = SqlDbType.Text;
    public Enum? Binary { get; set; }
    public Enum? VarBinary { get; set; }
    public Enum? Variant { get; set; } = SqlDbType.Variant;

}