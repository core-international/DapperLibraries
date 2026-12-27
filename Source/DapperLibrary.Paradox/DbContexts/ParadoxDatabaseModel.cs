using System;
using System.Globalization;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;

namespace DapperLibrary.Paradox.DbContexts;

public class ParadoxDatabaseModel : DatabaseModel
{
    public override string BeginDelimiter { get; } = "\"";
    public override string EndDelimiter { get; } = "\"";
    public override string EndOfStatement { get; } = ";";
    public override string ParameterPrefix { get; } = "@";
    public override string ParameterName { get; } = "Par";

    /// <summary>The widest Alpha field Paradox can store.</summary>
    public override string Max { get; } = "255";

    /// <summary>
    /// Paradox has no identity expression: an auto-incrementing column is its own field type
    /// (<c>AUTOINC</c>), not a modifier or a function that a SELECT can project.
    /// </summary>
    public override string? IdentityInitializer { get; set; } = null;

    /// <summary>The provider has no typed timestamp literal; a CAST from ISO text is the portable form.</summary>
    public override Func<DateTime, string>? FormatDatetimeAsString { get; set; } =
        d => $"CAST('{d.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}' AS TIMESTAMP)";

    public override IDatabaseModelTypes Types { get; } = new ParadoxDatabaseModelTypes();
    public override IDatabaseEnumTypes EnumTypes { get; } = new ParadoxDatabaseEnumTypes();

    protected override void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = new ParadoxDatabaseModel();
        base.OnCreatingClone(valueEventArgs);
    }
}
