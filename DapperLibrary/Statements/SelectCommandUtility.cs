using System.Linq;
using DapperLibrary.Extensions.BaseTypes;

namespace DapperLibrary.Statements;

/// <summary>
///     SelectCommandUtility class.
/// </summary>
public static class SelectCommandUtility
{
    /// <summary>
    ///     Converts the data table to a select statement.
    /// </summary>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="objects"></param>
    /// <param name="columns">The columns.</param>
    /// <returns>System.String.</returns>
    public static string ToSelect(string tableName, string where, object[] objects, params string[]? columns)
    {
        if (string.IsNullOrEmpty(where))
        {
            where = "1=1";
        }

        var join = "*";
        if (columns != null && columns.Length > 0)
        {
            join = string.Join(", ", columns.Select(c => c.EncloseInIdentifiers()).ToArray());
        }

        return $"select {join} from {tableName.EncloseInIdentifiers()} where {where}";
    }

    /// <summary>
    ///     Converts to select command text.
    /// </summary>
    /// <param name="tableName">Name of the loaded entity table.</param>
    /// <param name="columns">The columns.</param>
    /// <returns>System.String.</returns>
    public static string ToSelectCommandText(string tableName, params string[] columns)
    {
        return
            $"select {string.Join(", ", columns.Select(c => c.EncloseInIdentifiers()).ToArray())} from {tableName.EncloseInIdentifiers()}";
    }
}