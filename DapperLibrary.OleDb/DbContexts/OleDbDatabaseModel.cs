using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using System;

namespace DapperLibrary.OleDb.DbContexts;

public class OleDbDatabaseModel : DatabaseModel
{
    public override string BeginDelimiter { get; } = "[";
    public override string EndDelimiter { get; } = "]";
    public override string EndOfBatch { get; } = ";";
    public override string ParameterPrefix { get; } = "?";
    public override string ParameterName { get; } = "Par";
    public override string Max { get; } = string.Empty;
    public override IDatabaseModelTypes Types { get; } = new OleDbDatabaseModelTypes();
    public override IDatabaseEnumTypes EnumTypes { get; } = new OleDbDatabaseEnumTypes();
    protected override void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = new OleDbDatabaseModel();
        base.OnCreatingClone(valueEventArgs);
    }
}