using DapperLibrary.Model;

namespace DapperLibrary.DbContexts;

public abstract class DatabaseModelTypes : IDatabaseModelTypes
{
    public abstract string Guid { get; }

    public abstract string Variant { get; }

    public abstract string DateTimeOffset { get; }

    public abstract string Image { get; }

    public abstract string Decimal { get; }

    public abstract string Double { get; }

    public abstract string Byte { get; }

    public abstract string UInt16 { get; }

    public abstract string UInt32 { get; }

    public abstract string UInt64 { get; }

    public abstract string SByte { get; }

    public abstract string Single { get; }

    public abstract string VarChar { get; }

    public abstract string Char { get; }

    public abstract string Binary { get; }

    public abstract string VarBinary { get; }

    public abstract string Text { get; }

    public abstract string DateTime { get; }

    public abstract string Int64 { get; }

    public abstract string Int32 { get; }

    public abstract string Int16 { get; }

    public abstract string Bool { get; }
}