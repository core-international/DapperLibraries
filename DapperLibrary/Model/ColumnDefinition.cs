using System;
using Newtonsoft.Json;

namespace DapperLibrary.Model;

/// <summary>
///     ColumnDefinition class.
/// </summary>
public class ColumnDefinition
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ColumnDefinition" /> class.
    /// </summary>
    /// <param name="columnName">Name of the column.</param>
    /// <param name="columnType">Type of the column.</param>
    public ColumnDefinition(string columnName, Type columnType)
    {
        ColumnName = columnName;
        ColumnType = columnType;
    }

    /// <summary>
    ///     Gets or sets the name of the column.
    /// </summary>
    /// <value>The name of the column.</value>
    public string ColumnName { get; set; }

    /// <summary>
    ///     Gets or sets the type of the column.
    /// </summary>
    /// <value>The type of the column.</value>
    public Type ColumnType { get; set; }

    /// <summary>
    ///     Converts to string.
    /// </summary>
    /// <returns>
    ///     A <see cref="System.String" /> that represents this instance.
    /// </returns>
    public override string ToString()
    {
        return JsonConvert.SerializeObject(this);
    }
}