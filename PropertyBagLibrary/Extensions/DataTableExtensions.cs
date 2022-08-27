using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.Model;
using Newtonsoft.Json;

namespace PropertyBagLibrary.Extensions;

/// <summary>
///     DataTableExtensions class.
/// </summary>
public static class DataTableExtensions
{
    /// <summary>
    ///     Converts the non mandatory columns to property bag.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="mandatoryFields">The mandatory fields.</param>
    /// <param name="propertyBagColumnName">Name of the property bag.</param>
    /// <param name="columnDefinitions">The column definitions.</param>
    /// <returns></returns>
    public static bool ConvertNonMandatoryColumnsToPropertyBag(this DataTable dataTable, string[] mandatoryFields,
        string propertyBagColumnName, params ColumnDefinition[] columnDefinitions)
    {
        var toTransform = dataTable.Columns.Cast<DataColumn>().Where(c => !mandatoryFields.Contains(c.ColumnName))
            .ToArray();
        var b = false;
        if (toTransform.Length > 0)
        {
            foreach (var columnDefinition in columnDefinitions)
            {
                if (!dataTable.Columns.Contains(columnDefinition.ColumnName))
                {
                    dataTable.Columns.Add(columnDefinition.ColumnName, columnDefinition.ColumnType);
                }
            }

            if (!dataTable.Columns.Contains(propertyBagColumnName))
            {
                dataTable.Columns.Add(propertyBagColumnName, typeof(string));
            }
            else
            {
                b = true;
            }

            for (var r = 0; r < dataTable.Rows.Count; r++)
            {
                Dictionary<string, object> dictionary;
                if (b)
                {
                    dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(
                                     dataTable.Rows[r][propertyBagColumnName].ToString()) ??
                                 new Dictionary<string, object>();
                    foreach (var column in toTransform)
                    {
                        if (!dictionary.ContainsKey(column.ColumnName))
                        {
                            dictionary.Add(column.ColumnName, dataTable.Rows[r][column.ColumnName]);
                        }
                        else
                        {
                            dictionary[column.ColumnName] = dataTable.Rows[r][column.ColumnName];
                        }
                    }
                }
                else
                {
                    dictionary = new Dictionary<string, object>();
                    foreach (var column in toTransform)
                    {
                        dictionary.Add(column.ColumnName, dataTable.Rows[r][column.ColumnName]);
                    }
                }

                dataTable.Rows[r][propertyBagColumnName] = JsonConvert.SerializeObject(dictionary);
            }

            try
            {
                foreach (var column in toTransform)
                {
                    dataTable.Columns.Remove(column.ColumnName);
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        return true;
    }
}