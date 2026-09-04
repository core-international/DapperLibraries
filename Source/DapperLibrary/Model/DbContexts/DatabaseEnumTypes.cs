using System;
using DapperLibrary.Model;

namespace DapperLibrary.DbContexts;

public abstract class DatabaseEnumTypes : IDatabaseEnumTypes
{
    public abstract Enum? Bool { get; }

    public abstract Enum? DateTime { get; }
    
    public abstract Enum? DateTimeOffset { get; }
    
    public abstract Enum? SByte { get; }
    
    public abstract Enum? Int16 { get; }
    
    public abstract Enum? Guid { get; }
    
    public abstract Enum? Variant { get; }

    public abstract Enum? Char { get; }

    public abstract Enum? VarChar { get; }
    
    public abstract Enum? Text { get; }
    
    public abstract Enum? Binary { get; }
    
    public abstract Enum? VarBinary { get; }
    
    public abstract Enum? Image { get; }

    public abstract Enum? Single { get; }
    
    public abstract Enum? Int64 { get; }
    
    public abstract Enum? Int32 { get; }
    
    public abstract Enum? Double { get; }
    
    public abstract Enum? Byte { get; }
    
    public abstract Enum? UInt16 { get; }
    
    public abstract Enum? UInt32 { get; }
    
    public abstract Enum? UInt64 { get; }
    
    public abstract Enum? Decimal { get; }

}