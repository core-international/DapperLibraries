using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using System;

namespace DapperLibrary.SQLite.DbContexts;

public class SQLiteDatabaseModel : DatabaseModel
{
    public override string BeginDelimiter { get; } = "\"";
    public override string EndDelimiter { get; } = "\"";
    public override string EndOfBatch { get; } = ";";
    public override string ParameterPrefix { get; } = "$";
    public override string ParameterName { get; } = "Par";
    public override string Max { get; } = "65535";
    public override IDatabaseModelTypes Types { get; } = new SQLiteDatabaseModelTypes();
    public override IDatabaseEnumTypes EnumTypes { get; } = new SQLiteDatabaseEnumTypes();
    protected override void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = new SQLiteDatabaseModel();
        base.OnCreatingClone(valueEventArgs);
    }
}