using System.Data;

namespace SpreadsheetLibrary.Interfaces;

/// <summary>
///     ITableNameSetter interface
/// </summary>
public interface ITableNameSetter
{
    /// <summary>
    ///     Sets the table names.
    /// </summary>
    /// <param name="isCsv">if set to <c>true</c> [is CSV].</param>
    /// <param name="dataSet">The data set.</param>
    void SetTableNames(bool isCsv, DataSet dataSet);
}