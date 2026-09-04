using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using System;

namespace DapperLibrary.Oracle.DbContexts;

public class OracleDatabaseModel : DatabaseModel
{
    public override string BeginDelimiter { get; } = "\"";
    public override string EndDelimiter { get; } = "\"";
    public override string EndOfStatement { get; } = ";";
    public override string ParameterPrefix { get; } = ":";
    public override string Max { get; } = "MAX";
    public override IDatabaseModelTypes Types { get; } = new OracleDatabaseModelTypes();
    public override IDatabaseEnumTypes EnumTypes { get; } = new OracleDatabaseEnumTypes();
    protected override void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = new OracleDatabaseModel();
        base.OnCreatingClone(valueEventArgs);
    }
}