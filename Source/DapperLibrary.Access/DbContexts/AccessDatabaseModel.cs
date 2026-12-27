using System;
using System.Globalization;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;

namespace DapperLibrary.Access.DbContexts;

public class AccessDatabaseModel : DatabaseModel
{
    public override string BeginDelimiter { get; } = "[";
    public override string EndDelimiter { get; } = "]";
    public override string EndOfStatement { get; } = ";";
    public override string ParameterPrefix { get; } = "@";
    public override string ParameterName { get; } = "Par";

    /// <summary>The widest Short Text field Access can store.</summary>
    public override string Max { get; } = "255";

    /// <summary>
    /// Access has no identity expression: an AutoNumber is its own column type (<c>COUNTER</c> /
    /// <c>AUTOINCREMENT(seed, step)</c>), not a modifier or a function that a SELECT can project.
    /// </summary>
    public override string? IdentityInitializer { get; set; } = null;

    /// <summary>Access SQL writes date/time literals between <c>#</c> signs.</summary>
    public override Func<DateTime, string>? FormatDatetimeAsString { get; set; } =
        d => $"#{d.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}#";

    public override IDatabaseModelTypes Types { get; } = new AccessDatabaseModelTypes();
    public override IDatabaseEnumTypes EnumTypes { get; } = new AccessDatabaseEnumTypes();

    protected override void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = new AccessDatabaseModel();
        base.OnCreatingClone(valueEventArgs);
    }
}
