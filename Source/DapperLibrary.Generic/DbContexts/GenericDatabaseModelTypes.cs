using DapperLibrary.Model;

namespace DapperLibrary.Generic.DbContexts;

public class GenericDatabaseModelTypes : IDatabaseModelTypes
{

    public virtual string Guid { get; set; } = "uniqueidentifier";

    public virtual string Variant { get; set; } = "sql_variant";
    
    public virtual string DateTimeOffset { get; set; } = "datetimeoffset";
    
    public virtual string Image { get; set; } = "varbinary(MAX)";
    
    public virtual string Decimal { get; set; } = "decimal(18, 6)";

    public virtual string Double { get; set; } = "double";
    
    public virtual string Byte { get; set; } = "tinyint";
    
    public virtual string UInt16 { get; set; } = "smallint";
    
    public virtual string UInt32 { get; set; } = "int";
    
    public virtual string UInt64 { get; set; } = "bigint";
    
    public virtual string SByte { get; set; } = "smallint";

    public virtual string Single { get; set; } = " single";

    public virtual string VarChar { get; set; } = "nvarchar({0})";

    public virtual string Char { get; set; } = "nchar({0})";

    public virtual string Binary { get; set; } = "binary({0})";

    public virtual string VarBinary { get; set; } = "varbinary({0})";

    public virtual string Text { get; set; } = "nvarchar(MAX)";

    public virtual string DateTime { get; set; } = "datetime";

    public virtual string Int64 { get; set; } = "bigint";

    public virtual string Int32 { get; set; } = "int";

    public virtual string Int16 { get; set; } = "smallint";

    public virtual string Bool { get; set; } = "bit";
}