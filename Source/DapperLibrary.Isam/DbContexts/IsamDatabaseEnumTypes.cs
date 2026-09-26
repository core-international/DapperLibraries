using System;
using DapperLibrary.DbContexts;
using Isam.Data.IsamClient;

namespace DapperLibrary.Isam.DbContexts;

/// <remarks><see cref="IsamDbType" /> values are the shared engine's column-type codes.</remarks>
public class IsamDatabaseEnumTypes : DatabaseEnumTypes
{
    public override Enum? Bool { get; } = IsamDbType.Boolean;
    public override Enum? DateTime { get; } = IsamDbType.DateTime;
    public override Enum? DateTimeOffset { get; } = IsamDbType.DateTime;
    public override Enum? Char { get; } = IsamDbType.Text;
    public override Enum? VarChar { get; } = IsamDbType.Text;
    public override Enum? Text { get; } = IsamDbType.Memo;
    public override Enum? Binary { get; } = IsamDbType.Binary;
    public override Enum? VarBinary { get; } = IsamDbType.OleObject;
    public override Enum? Image { get; } = IsamDbType.OleObject;
    public override Enum? Decimal { get; } = IsamDbType.Decimal;
    public override Enum? Single { get; } = IsamDbType.Single;
    public override Enum? Double { get; } = IsamDbType.Double;
    public override Enum? Byte { get; } = IsamDbType.Byte;
    public override Enum? UInt16 { get; } = IsamDbType.Long;
    public override Enum? UInt32 { get; } = IsamDbType.Decimal;
    public override Enum? UInt64 { get; } = IsamDbType.Decimal;
    public override Enum? Int64 { get; } = IsamDbType.BigInt;
    public override Enum? Int32 { get; } = IsamDbType.Long;
    public override Enum? SByte { get; } = IsamDbType.Short;
    public override Enum? Int16 { get; } = IsamDbType.Short;
    public override Enum? Guid { get; } = IsamDbType.Guid;
    public override Enum? Variant { get; } = null;
}
