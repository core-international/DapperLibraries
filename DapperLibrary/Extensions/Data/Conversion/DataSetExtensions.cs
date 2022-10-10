using System.Data;

namespace DapperLibrary.Extensions.Data.Conversion;

/// <summary>
///     DataSetExtensions class.
/// </summary>
public static class DataSetExtensions
{
    /// <summary>
    ///     Tables the name.
    /// </summary>
    /// <param name="table">The table.</param>
    /// <returns>System.String.</returns>
    public static string GetTableName(this DataTable table)
    {
        return string.IsNullOrEmpty(table.TableName) ? "Sheet" : table.TableName;
    }
}