using System;

namespace DapperLibrary.Model;

public interface IDatabaseModelTypes
{
    string Bool { get; }
    
    string DateTime { get; }
    
    string DateTimeOffset { get; }
    
    string Char { get; }
    
    string VarChar { get; }
    
    string Text { get; }
    
    string Binary { get; }
    
    string VarBinary { get; }
    
    string Image { get; }

    string Decimal { get; }
    
    string Single { get; }

    string Double { get; }
    
    string Byte { get; }
    
    string UInt16 { get; }
    
    string UInt32 { get; }
    
    string UInt64 { get; }
    
    string SByte { get; }
    
    string Int16 { get; }
    
    string Int32 { get; }
    
    string Int64 { get; }
    
    string Guid { get; }
    
    string Variant { get; }

}