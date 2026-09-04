using System;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;

namespace DapperLibrary.Firebird.DbContexts;

public class FirebirdDatabaseModel : DatabaseModel
{
    public override string BeginDelimiter { get; } = "\"";
    public override string EndDelimiter { get; } = "\"";
    public override string EndOfStatement { get; } = ";";
    public override string ParameterPrefix { get; } = ":";
    public override string ParameterName { get; } = "Par";
    public override string Max { get; } = "32765";
    public override IDatabaseModelTypes Types { get; } = new FirebirdDatabaseModelTypes();
    public override IDatabaseEnumTypes EnumTypes { get; }= new FirebirdDatabaseEnumTypes();
    protected override void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = new FirebirdDatabaseModel();
        base.OnCreatingClone(valueEventArgs);
    }
}