using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Newtonsoft.Json;

namespace PropertyBagLibrary.Extensions;

/// <summary>
///     PropertyBagHelper class.
/// </summary>
public static class PropertyBagHelper
{
    /// <summary>
    ///     Enriches the property bag with non available properties.
    /// </summary>
    /// <param name="referenceTable">The reference table.</param>
    /// <param name="referenceTableRow">The reference table row.</param>
    /// <param name="dateTime">The date time.</param>
    /// <param name="loadedEntityTableRow">The loaded entity table row.</param>
    /// <param name="propertyBagColumnName">Name of the property bag.</param>
    /// <param name="modifiedDateName">Name of the modified date.</param>
    public static void EnrichPropertyBagWithNonAvailableProperties(this DataTable referenceTable,
        DataRow referenceTableRow,
        DateTime dateTime, DataRow loadedEntityTableRow, string propertyBagColumnName, string modifiedDateName)
    {
        var strings = referenceTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();
        var propertyBags = referenceTableRow.GetDictionariesFromPropertyBags(
            referenceTable.Columns[propertyBagColumnName]);
        foreach (var column in loadedEntityTableRow!.Table.Columns.Cast<DataColumn>()
                     .Where(c => !strings.Contains(c.ColumnName)))
        {
            propertyBags.Add(column.ColumnName, loadedEntityTableRow[column.ColumnName]);
        }

        referenceTableRow[modifiedDateName] = dateTime;
        referenceTableRow.SavePatchedDictionaryToPropertyBag(referenceTable.Columns[propertyBagColumnName],
            propertyBags);
    }

    /// <summary>
    ///     Enriches the reference table with values from loaded table.
    /// </summary>
    /// <param name="referenceTable">The reference table.</param>
    /// <param name="referenceTableRow">The reference table row.</param>
    /// <param name="dateTime">The date time.</param>
    /// <param name="loadedEntityTableRow">The loaded entity table row.</param>
    /// <param name="propertyBagColumnName">Name of the property bag.</param>
    /// <param name="modifiedDateName">Name of the modified date.</param>
    public static void EnrichReferenceTableWithValuesFromLoadedTable(this DataTable referenceTable,
        DataRow referenceTableRow,
        DateTime dateTime, DataRow loadedEntityTableRow, string propertyBagColumnName, string modifiedDateName)
    {
        foreach (DataColumn column in referenceTable.Columns)
        {
            referenceTableRow.EnrichReferenceTableColumnWithValuesFromLoadedTable(dateTime, column,
                loadedEntityTableRow, propertyBagColumnName, modifiedDateName);
        }
    }

    /// <summary>
    ///     Gets the dictionaries from property bags.
    /// </summary>
    /// <param name="tableRow">The table row.</param>
    /// <param name="column">The column.</param>
    /// <returns></returns>
    public static Dictionary<string, object> GetDictionariesFromPropertyBags(this DataRow tableRow,
        DataColumn column)
    {
        return JsonConvert.DeserializeObject<Dictionary<string, object>>(
                   tableRow[column.ColumnName]
                       .ToString()) ??
               new Dictionary<string, object>();
    }

    /// <summary>
    ///     Manages the property bag properties.
    /// </summary>
    /// <param name="referenceTableRow">The reference table row.</param>
    /// <param name="dateTime">The date time.</param>
    /// <param name="loadedEntityTableRow">The loaded entity table row.</param>
    /// <param name="column">The column.</param>
    /// <param name="modifiedDateName">Name of the modified date.</param>
    public static void ManagePropertyBagProperties(this DataRow referenceTableRow, object dateTime,
        DataRow loadedEntityTableRow,
        DataColumn column, string modifiedDateName)
    {
        var modified = false;
        if (loadedEntityTableRow != null)
        {
            GetDictionariesFromPropertyBags(referenceTableRow, loadedEntityTableRow, column,
                out var referenceDictionary, out var loadedDictionary);

            foreach (var key in loadedDictionary.Keys)
            {
                modified = PatchPropertyIfNeeded(dateTime, referenceDictionary, key, loadedDictionary, modified,
                    modifiedDateName);
            }

            if (modified)
            {
                SavePatchedDictionaryToPropertyBag(referenceTableRow, column, referenceDictionary);
            }
        }
    }

    /// <summary>
    ///     Saves the patched dictionary to property bag.
    /// </summary>
    /// <param name="tableRow">The table row.</param>
    /// <param name="column">The column.</param>
    /// <param name="referenceDictionary">The reference dictionary.</param>
    public static void SavePatchedDictionaryToPropertyBag(this DataRow tableRow, DataColumn column,
        Dictionary<string, object> referenceDictionary)
    {
        tableRow[column.ColumnName] = JsonConvert.SerializeObject(referenceDictionary);
    }

    private static void EnrichReferenceTableColumnWithValuesFromLoadedTable(this DataRow referenceTableRow,
        DateTime dateTime,
        DataColumn column, DataRow loadedEntityTableRow, string propertyBagColumnName, string modifiedDateName)
    {
        if (column.ColumnName == propertyBagColumnName)
        {
            referenceTableRow.ManagePropertyBagProperties(dateTime, loadedEntityTableRow, column, modifiedDateName);
        }
        else if (loadedEntityTableRow != null &&
                 string.IsNullOrWhiteSpace(referenceTableRow[column.ColumnName].ToString()) &&
                 loadedEntityTableRow.Table.Columns.Contains(column.ColumnName) &&
                 !string.IsNullOrWhiteSpace(loadedEntityTableRow[column.ColumnName].ToString()))
        {
            referenceTableRow[column.ColumnName] = loadedEntityTableRow[column.ColumnName];
            referenceTableRow[modifiedDateName] = dateTime;
        }
    }

    /// <summary>
    ///     Gets the dictionaries from property bags.
    /// </summary>
    /// <param name="tableRow">The table row.</param>
    /// <param name="loadedEntityTableRow">The loaded entity table row.</param>
    /// <param name="column">The column.</param>
    /// <param name="referenceDictionary">The reference dictionary.</param>
    /// <param name="loadedDictionary">The loaded dictionary.</param>
    private static void GetDictionariesFromPropertyBags(DataRow tableRow, DataRow loadedEntityTableRow,
        DataColumn column, out Dictionary<string, object> referenceDictionary,
        out Dictionary<string, object> loadedDictionary)
    {
        referenceDictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(
                                  tableRow[column.ColumnName]
                                      .ToString()) ??
                              new Dictionary<string, object>();
        loadedDictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(
                               loadedEntityTableRow[column.ColumnName]
                                   .ToString()) ??
                           new Dictionary<string, object>();
    }

    /// <summary>
    ///     Patches the property if needed.
    /// </summary>
    /// <param name="dateTime">The date time.</param>
    /// <param name="referenceDictionary">The reference dictionary.</param>
    /// <param name="key">The key.</param>
    /// <param name="loadedDictionary">The loaded dictionary.</param>
    /// <param name="modified">if set to <c>true</c> [modified].</param>
    /// <param name="modifiedDateName">Name of the modified date.</param>
    /// <returns></returns>
    private static bool PatchPropertyIfNeeded(object dateTime, Dictionary<string, object> referenceDictionary,
        string key,
        Dictionary<string, object> loadedDictionary, bool modified, string modifiedDateName)
    {
        if ((!referenceDictionary.ContainsKey(key) ||
             string.IsNullOrWhiteSpace(referenceDictionary[key]?.ToString() ?? string.Empty)) &&
            !(loadedDictionary.ContainsKey(key) &&
              string.IsNullOrWhiteSpace(loadedDictionary[key]?.ToString() ?? string.Empty)))
        {
            if (!referenceDictionary.ContainsKey(key))
            {
                referenceDictionary.Add(key, loadedDictionary[key]);
            }
            else
            {
                referenceDictionary[key] = loadedDictionary[key];
            }

            referenceDictionary[modifiedDateName] = dateTime;
            modified = true;
        }

        return modified;
    }
}