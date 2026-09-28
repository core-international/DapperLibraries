namespace DapperLibrary.Isam.DbContexts.FoxPro;

/// <remarks>
/// The shared Jet map, with the one column FoxPro has and dBASE has not: a <c>T</c> field, which holds a date
/// and a time. A plain <c>DATETIME</c> would be a date-only <c>D</c> field in either format, silently dropping
/// the time of day from every value written through it.
/// </remarks>
public class FoxProDatabaseModelTypes : IsamDatabaseModelTypes
{
    /// <summary>Date/Time Extended, the FoxPro <c>T</c> field: date and time.</summary>
    public override string DateTime { get; } = "DATETIME2";

    /// <inheritdoc cref="DateTime" />
    public override string DateTimeOffset { get; } = "DATETIME2";
}
