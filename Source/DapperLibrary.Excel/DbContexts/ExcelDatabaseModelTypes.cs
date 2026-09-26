using DapperLibrary.Isam.DbContexts;

namespace DapperLibrary.Excel.DbContexts;

/// <remarks>
/// A worksheet cell holds a string, a double, a bool or a date. The overrides below pick, for each CLR type,
/// the column the workbook back end actually reads back as that type: a column type it does not handle comes
/// back as the cell's raw double or string instead.
/// <para>
/// Every number is a cell's number, which carries fifteen significant digits - narrower than the double it
/// travels as, so a sixteen-digit integer comes back rounded whatever column it went into. <c>Binary</c>,
/// <c>VarBinary</c>, <c>Image</c> and <c>Variant</c> have no cell representation at all: keep bytes out of a
/// workbook.
/// </para>
/// </remarks>
public class ExcelDatabaseModelTypes : IsamDatabaseModelTypes
{
    /// <summary>
    /// DECIMAL, not BIGINT: the back end reads a DECIMAL column back as a decimal, a BIGINT one as a raw double.
    /// It is still a cell, so fifteen significant digits is the limit either way.
    /// </summary>
    public override string Int64 { get; } = "DECIMAL(19,0)";

    /// <summary>A cell cannot hold a 16-bit number; INTEGER is the narrowest one read back as an integer.</summary>
    public override string Int16 { get; } = "INTEGER";

    public override string SByte { get; } = "INTEGER";
    public override string Byte { get; } = "INTEGER";

    /// <summary>A cell holds a double; REAL would come back as a raw double anyway.</summary>
    public override string Single { get; } = "DOUBLE";

    /// <summary>No GUID cell: its 36-character text is exact and readable by anything.</summary>
    public override string Guid { get; } = "CHAR(36)";
}
