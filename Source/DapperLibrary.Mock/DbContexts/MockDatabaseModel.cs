using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using System;

namespace DapperLibrary.Mock.DbContexts;

public class MockDatabaseModel : DatabaseModel
{
    public override string BeginDelimiter { get; } = "[";
    public override string EndDelimiter { get; } = "]";
    public override string ParameterPrefix { get; } = "@";
    public override string Max { get; } = "MAX";
    public override IDatabaseModelTypes Types { get; } = new MockDatabaseModelTypes();
    public override IDatabaseEnumTypes EnumTypes { get; } = new MockDatabaseEnumTypes();
    protected override void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = new MockDatabaseModel();
        base.OnCreatingClone(valueEventArgs);
    }
}