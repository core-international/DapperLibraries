using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using System;

namespace DapperLibrary.Postgres.DbContexts;

public class PostgresDatabaseModel : DatabaseModel
{
    public override string BeginDelimiter { get; } = "\"";
    public override string EndDelimiter { get; } = "\"";
    public override string EndOfStatement { get; } = ";";
    public override string ParameterPrefix { get; } = "@";
    public override string ParameterName { get; } = "Par";
    public override string Max { get; } = "65535";
    public override IDatabaseModelTypes Types { get; } = new PostgresDatabaseModelTypes();
    public override IDatabaseEnumTypes EnumTypes { get; } = new PostgresDatabaseEnumTypes();
    protected override void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = new PostgresDatabaseModel();
        base.OnCreatingClone(valueEventArgs);
    }
}