using System.Linq;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Model;

namespace DapperLibrary.Statements;

/// <summary>
///     SelectCommandUtility class.
/// </summary>
public static class SelectCommandUtility
{
    /// <summary>
    ///     Converts the data table to a select statement.
    /// </summary>
    /// <param name="databaseModel"></param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="where">The where.</param>
    /// <param name="objects"></param>
    /// <param name="columns">The columns.</param>
    /// <returns>System.String.</returns>
    public static string ToSelect(DatabaseModel databaseModel ,string tableName, string where, object[] objects, params string[]? columns)
    {
        if (string.IsNullOrEmpty(where))
        {
            where = "1=1";
        }

        var join = "*";
        if (columns is { Length: > 0 })
        {
            join = string.Join(", ", columns.Select(c => databaseModel.EncloseInIdentifiers(c)).ToArray());
        }

        return $"select {join} from {databaseModel.EncloseInIdentifiers(tableName)} where {where}";
    }

    /// <summary>
    ///     Converts to select command text.
    /// </summary>
    /// <param name="databaseModel"></param>
    /// <param name="tableName">Name of the loaded entity table.</param>
    /// <param name="columns">The columns.</param>
    /// <returns>System.String.</returns>
    public static string ToSelectCommandText(DatabaseModel databaseModel,string tableName, params string[] columns)
    {
        return
            $"select {string.Join(", ", columns.Select(c => databaseModel.EncloseInIdentifiers(c)).ToArray())} from {databaseModel.EncloseInIdentifiers(tableName)}";
    }
}