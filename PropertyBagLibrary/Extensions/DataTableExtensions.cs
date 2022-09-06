using System;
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
    /// <param name="additionalColumnsToAdd">The column definitions.</param>
    /// <returns></returns>
    public static bool ConvertNonMandatoryColumnsToPropertyBag(this DataTable dataTable, string[] mandatoryFields,
        string propertyBagColumnName, params ColumnDefinition[] additionalColumnsToAdd)
    {
        var columnsToPutInPropertyBag = GetColumnsToPutInPropertyBag(dataTable, mandatoryFields);
        var hasPropertyBag = false;
        if (columnsToPutInPropertyBag.Length > 0)
        {
            AddImplicitMandatoryColumns(dataTable, additionalColumnsToAdd);

            hasPropertyBag = AddPropertyBagIfNeeded(dataTable, propertyBagColumnName, hasPropertyBag);

            for (var rowIndex = 0; rowIndex < dataTable.Rows.Count; rowIndex++)
            {
                ProcessRow(dataTable, propertyBagColumnName, hasPropertyBag, rowIndex, columnsToPutInPropertyBag);
            }

            try
            {
                RemoveColumnsPutInPropertyBag(dataTable, columnsToPutInPropertyBag);
            }
            catch
            {
                return false;
            }

            return true;
        }

        return true;
    }

    /// <summary>
    ///     Adds the implicit mandatory columns.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="implicitMandatoryColumns">The implicit mandatory columns.</param>
    private static void AddImplicitMandatoryColumns(DataTable dataTable, ColumnDefinition[] implicitMandatoryColumns)
    {
        foreach (var columnDefinition in implicitMandatoryColumns)
        {
            if (!dataTable.Columns.Contains(columnDefinition.ColumnName))
            {
                dataTable.Columns.Add(columnDefinition.ColumnName, columnDefinition.ColumnType);
            }
        }
    }

    /// <summary>
    ///     Adds the property bag if needed.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="propertyBagColumnName">Name of the property bag column.</param>
    /// <param name="hasPropertyBag">if set to <c>true</c> [has property bag].</param>
    /// <returns></returns>
    private static bool AddPropertyBagIfNeeded(DataTable dataTable, string propertyBagColumnName, bool hasPropertyBag)
    {
        if (!dataTable.Columns.Contains(propertyBagColumnName))
        {
            dataTable.Columns.Add(propertyBagColumnName, typeof(string));
        }
        else
        {
            hasPropertyBag = true;
        }

        return hasPropertyBag;
    }

    /// <summary>
    ///     Gets the columns to put in property bag.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="mandatoryFields">The mandatory fields.</param>
    /// <returns></returns>
    private static DataColumn[] GetColumnsToPutInPropertyBag(DataTable dataTable, string[] mandatoryFields)
    {
        return dataTable.Columns.Cast<DataColumn>().Where(c => !mandatoryFields.Contains(c.ColumnName)).ToArray()
            ;
    }

    /// <summary>
    ///     Processes the row.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="propertyBagColumnName">Name of the property bag column.</param>
    /// <param name="hasPropertyBag">if set to <c>true</c> [has property bag].</param>
    /// <param name="rowIndex">Index of the row.</param>
    /// <param name="columnsToPutInPropertyBag">The columns to put in property bag.</param>
    private static void ProcessRow(DataTable dataTable, string propertyBagColumnName, bool hasPropertyBag, int rowIndex,
        params DataColumn[] columnsToPutInPropertyBag)
    {
        Dictionary<string, object> dictionary;
        if (hasPropertyBag)
        {
            dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(
                             dataTable.Rows[rowIndex][propertyBagColumnName].ToString()) ??
                         new Dictionary<string, object>();
            foreach (var column in columnsToPutInPropertyBag)
            {
                if (!dictionary.ContainsKey(column.ColumnName))
                {
                    dictionary.Add(column.ColumnName, dataTable.Rows[rowIndex][column.ColumnName]);
                }
                else
                {
                    if ((dictionary[column.ColumnName] == null || dictionary[column.ColumnName] == DBNull.Value) &&
                        dataTable.Rows[rowIndex][column.ColumnName] != null &&
                        dataTable.Rows[rowIndex][column.ColumnName] != DBNull.Value)
                    {
                        dictionary[column.ColumnName] = dataTable.Rows[rowIndex][column.ColumnName];
                    }
                }
            }
        }
        else
        {
            dictionary = new Dictionary<string, object>();
            foreach (var column in columnsToPutInPropertyBag)
            {
                var value = dataTable.Rows[rowIndex][column.ColumnName];
                dictionary.Add(column.ColumnName, value);
            }
        }

        dataTable.Rows[rowIndex][propertyBagColumnName] = JsonConvert.SerializeObject(dictionary);
    }

    /// <summary>
    ///     Removes the columns put in property bag.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="columnsToPutInPropertyBag">The columns to put in property bag.</param>
    private static void RemoveColumnsPutInPropertyBag(DataTable dataTable, DataColumn[] columnsToPutInPropertyBag)
    {
        foreach (var column in columnsToPutInPropertyBag)
        {
            dataTable.Columns.Remove(column.ColumnName);
        }
    }
}