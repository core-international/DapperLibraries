using System;
using DapperLibrary.DbContexts;
using NpgsqlTypes;

namespace DapperLibrary.Postgres.DbContexts;

public class PostgresDatabaseEnumTypes : DatabaseEnumTypes
{
    public override Enum? Bool { get; } = NpgsqlDbType.Boolean;
    public override Enum? DateTime { get; } = NpgsqlDbType.Date;
    public override Enum? DateTimeOffset { get; } = NpgsqlDbType.TimestampTz;
    public override Enum? Char { get; } = NpgsqlDbType.Char;
    public override Enum? VarChar { get; } = NpgsqlDbType.Varchar;
    public override Enum? Text { get; } = NpgsqlDbType.Text;
    public override Enum? Binary { get; } = NpgsqlDbType.Bytea;
    public override Enum? VarBinary { get; } = NpgsqlDbType.Bytea;
    public override Enum? Image { get; } = NpgsqlDbType.Bytea;
    public override Enum? Decimal { get; } = NpgsqlDbType.Numeric;
    public override Enum? Single { get; } = NpgsqlDbType.Real;
    public override Enum? Double { get; } = NpgsqlDbType.Double;
    public override Enum? Byte { get; } = NpgsqlDbType.Smallint;
    public override Enum? UInt16 { get; } = NpgsqlDbType.Smallint;
    public override Enum? UInt32 { get; } = NpgsqlDbType.Integer;
    public override Enum? UInt64 { get; } = NpgsqlDbType.Bigint;
    public override Enum? Int64 { get; } = NpgsqlDbType.Bigint;
    public override Enum? Int32 { get; } = NpgsqlDbType.Integer;
    public override Enum? SByte { get; } = NpgsqlDbType.Smallint;
    public override Enum? Int16 { get; } = NpgsqlDbType.Smallint;
    public override Enum? Guid { get; } = NpgsqlDbType.Uuid;
    public override Enum? Variant { get; } = NpgsqlDbType.Jsonb;
}