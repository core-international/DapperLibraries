using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using System;

namespace DapperLibrary.SqlServer.DbContexts;

public class SqlDatabaseModel : DatabaseModel
{
    public override string BeginDelimiter { get; } = "[";

    public override string EndDelimiter { get; } = "]";

    public override string EndOfBatch { get; } = "GO";

    public override string ParameterPrefix { get; } = "@";

    public override string ParameterName { get; } = "Par";

    public override string Max { get; } = "MAX";

    public override Func<DateTime, string>? FormatDatetimeAsString { get; set; } =
        AsStringExtensionInternal.FormatSqlServerDatetime;

    public override IDatabaseModelTypes Types { get; } = new SqlDatabaseModelTypes();

    public override IDatabaseEnumTypes EnumTypes { get; } = new SqlDatabaseEnumTypes();
    protected override void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = new SqlDatabaseModel();
        base.OnCreatingClone(valueEventArgs);
    }
}