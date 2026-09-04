namespace DapperLibrary.DbContexts;

public class SqlDatabaseModelTypes : DatabaseModelTypes
{

    public override string Guid { get; } = "uniqueidentifier";

    public override string Variant { get; } = "sql_variant";
    
    public override string DateTimeOffset { get; } = "datetimeoffset";
    
    public override string Image { get; } = "varbinary(MAX)";
    
    public override string Decimal { get; } = "decimal";

    public override string Double { get; } = "float";
    
    public override string Byte { get; } = "tinyint";
    
    public override string UInt16 { get; } = "smallint";
    
    public override string UInt32 { get; } = "int";
    
    public override string UInt64 { get; } = "bigint";
    
    public override string SByte { get; } = "smallint";

    public override string Single { get; } = "real";

    public override string VarChar { get; } = "nvarchar({0})";

    public override string Char { get; } = "nchar({0})";

    public override string Binary { get; } = "binary({0})";

    public override string VarBinary { get; } = "varbinary({0})";

    public override string Text { get; } = "nvarchar(MAX)";

    public override string DateTime { get; } = "datetime";

    public override string Int64 { get; } = "bigint";

    public override string Int32 { get; } = "int";

    public override string Int16 { get; } = "smallint";

    public override string Bool { get; } = "bit";
}