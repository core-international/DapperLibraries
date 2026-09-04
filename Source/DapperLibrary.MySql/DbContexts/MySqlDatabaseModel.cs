using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using System;

namespace DapperLibrary.MySql.DbContexts;

public class MySqlDatabaseModel : DatabaseModel
{
    public override string BeginDelimiter { get; } = "`";
    public override string EndDelimiter { get; } = "`";
    public override string EndOfStatement { get; } = ";";
    public override string ParameterPrefix { get; } = "@";
    public override string ParameterName { get; } = "Par";
    public override string Max { get; } = "MAX";
    public override IDatabaseModelTypes Types { get; } = new MySqlDatabaseModelTypes();
    public override IDatabaseEnumTypes EnumTypes { get; } = new MySqlDatabaseEnumTypes();
    protected override void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = new MySqlDatabaseModel();
        base.OnCreatingClone(valueEventArgs);
    }
}