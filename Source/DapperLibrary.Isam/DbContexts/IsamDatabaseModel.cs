using System;
using System.Globalization;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;

namespace DapperLibrary.Isam.DbContexts;

/// <remarks>
/// One dialect serves every ISAM the provider reaches, because they all run the same Jet SQL engine:
/// what changes from a dBASE directory to an HTML document is the connection string, not the SQL.
/// </remarks>
public class IsamDatabaseModel : DatabaseModel
{
    public override string BeginDelimiter { get; } = "[";
    public override string EndDelimiter { get; } = "]";
    public override string EndOfStatement { get; } = ";";
    public override string ParameterPrefix { get; } = "@";
    public override string ParameterName { get; } = "Par";

    /// <summary>The widest Text column the Jet engine accepts; past it a column is a Memo.</summary>
    public override string Max { get; } = "255";

    /// <summary>
    /// No ISAM numbers a <c>COUNTER</c> column: the engines store it as a plain number and leave it to the
    /// INSERT, so there is no identity expression for a SELECT to project.
    /// </summary>
    public override string? IdentityInitializer { get; set; } = null;

    /// <summary>Jet SQL writes date/time literals between <c>#</c> signs.</summary>
    public override Func<DateTime, string>? FormatDatetimeAsString { get; set; } =
        d => $"#{d.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}#";

    public override IDatabaseModelTypes Types { get; } = new IsamDatabaseModelTypes();
    public override IDatabaseEnumTypes EnumTypes { get; } = new IsamDatabaseEnumTypes();

    /// <summary>
    /// The instance <see cref="DatabaseModel.Clone" /> hands back. A derived dialect overrides this instead of
    /// <see cref="OnCreatingClone" />, so that cloning it yields its own type rather than this one.
    /// </summary>
    protected virtual IsamDatabaseModel CreateInstance()
    {
        return new IsamDatabaseModel();
    }

    protected override void OnCreatingClone(ValueEventArgs<IDatabaseModel> valueEventArgs)
    {
        valueEventArgs.Value = CreateInstance();

        // Raised last, so a CreatingClone subscriber can still replace the clone.
        base.OnCreatingClone(valueEventArgs);
    }
}
