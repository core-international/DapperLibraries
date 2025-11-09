using System;
using DapperLibrary.DbContexts;

// ReSharper disable UnassignedGetOnlyAutoProperty

namespace DapperLibrary.Mock.DbContexts;

public class MockDatabaseEnumTypes : DatabaseEnumTypes
{
    public override Enum? Bool { get; }
    public override Enum? DateTime { get; }
    public override Enum? DateTimeOffset { get; }
    public override Enum? Char { get; }
    public override Enum? VarChar { get; }
    public override Enum? Text { get; }
    public override Enum? Binary { get; }
    public override Enum? VarBinary { get; }
    public override Enum? Image { get; }
    public override Enum? Decimal { get; }
    public override Enum? Single { get; }
    public override Enum? Double { get; }
    public override Enum? Byte { get; }
    public override Enum? UInt16 { get; }
    public override Enum? UInt32 { get; }
    public override Enum? UInt64 { get; }
    public override Enum? Int64 { get; }
    public override Enum? Int32 { get; }
    public override Enum? SByte { get; }
    public override Enum? Int16 { get; }
    public override Enum? Guid { get; }
    public override Enum? Variant { get; }
}