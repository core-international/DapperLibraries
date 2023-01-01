using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.Extensions.BaseTypes;
using Newtonsoft.Json;

namespace PropertyBagLibrary.Extensions;

/// <summary>
///     PropertyBagHelper class.
/// </summary>
public static class PropertyBagHelper
{
    /// <summary>
    ///     Enriches the consolidated table with values from loaded table.
    /// </summary>
    /// <param name="consolidatedTable">The consolidated table.</param>
    /// <param name="consolidatedTableRow">The consolidated table row.</param>
    /// <param name="dateTime">The date time.</param>
    /// <param name="loadedEntityTableRow">The loaded entity table row.</param>
    /// <param name="propertyBagColumnName">Name of the property bag.</param>
    /// <param name="modifiedDateName">Name of the modified date.</param>
    public static bool EnrichConsolidatedTableWithValuesFromLoadedTable(this DataTable consolidatedTable, DataRow consolidatedTableRow,
        DateTime dateTime, DataRow? loadedEntityTableRow, string propertyBagColumnName, string modifiedDateName)
    {
        var modified = false;
        foreach (DataColumn? column in consolidatedTable.Columns)
        {
            modified |= consolidatedTableRow.EnrichConsolidatedTableColumnWithValuesFromLoadedTable(dateTime, column,
                loadedEntityTableRow, propertyBagColumnName, modifiedDateName);
        }

        return modified;
    }

    /// <summary>
    ///     Enriches the property bag with non available properties.
    /// </summary>
    /// <param name="consolidatedTable">The consolidated table.</param>
    /// <param name="consolidatedTableRow">The consolidated table row.</param>
    /// <param name="dateTime">The date time.</param>
    /// <param name="loadedEntityTableRow">The loaded entity table row.</param>
    /// <param name="propertyBagColumnName">Name of the property bag.</param>
    /// <param name="modifiedDateName">Name of the modified date.</param>
    public static bool EnrichPropertyBagWithNonAvailableProperties(this DataTable consolidatedTable, DataRow consolidatedTableRow,
        DateTime dateTime, DataRow loadedEntityTableRow, string propertyBagColumnName, string modifiedDateName)
    {
        var modified = false;
        var strings = consolidatedTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();
        var propertyBags = consolidatedTableRow.GetDictionariesFromPropertyBags(
            consolidatedTable.Columns[propertyBagColumnName]);
        foreach (var column in loadedEntityTableRow!.Table.Columns.Cast<DataColumn>()
                     .Where(c => !strings.Contains(c.ColumnName)))
        {
            if (!propertyBags.ContainsKey(column.ColumnName))
            {
                propertyBags.Add(column.ColumnName, loadedEntityTableRow[column.ColumnName]);
                modified = true;
            }
        }

        if (modified)
        {
            consolidatedTableRow[modifiedDateName] = dateTime;
            consolidatedTableRow.SavePatchedDictionaryToPropertyBag(consolidatedTable.Columns[propertyBagColumnName],
                propertyBags!);
        }

        return modified;
    }

    /// <summary>
    ///     Gets the dictionaries from property bags.
    /// </summary>
    /// <param name="tableRow">The table row.</param>
    /// <param name="column">The column.</param>
    /// <returns></returns>
    public static Dictionary<string, object?> GetDictionariesFromPropertyBags(this DataRow tableRow,
        DataColumn? column)
    {
        if (column != null)
        {
            return JsonConvert.DeserializeObject<Dictionary<string, object?>>(
                       tableRow[column.ColumnName].ToString() ?? string.Empty);
        }

        return new Dictionary<string, object?>();
    }

    /// <summary>
    ///     Manages the property bag properties.
    /// </summary>
    /// <param name="consolidatedTableRow">The consolidated table row.</param>
    /// <param name="dateTime">The date time.</param>
    /// <param name="loadedEntityTableRow">The loaded entity table row.</param>
    /// <param name="column">The column.</param>
    /// <param name="modifiedDateName">Name of the modified date.</param>
    public static bool ManagePropertyBagProperties(this DataRow consolidatedTableRow, object dateTime,
        DataRow? loadedEntityTableRow, DataColumn? column, string modifiedDateName)
    {
        var modified = false;
        if (loadedEntityTableRow != null)
        {
            GetDictionariesFromPropertyBags(consolidatedTableRow, loadedEntityTableRow, column,
                out var consolidatedDictionary, out var loadedDictionary);

            foreach (var key in loadedDictionary.Keys)
            {
                modified = PatchPropertyIfNeeded(dateTime, consolidatedDictionary, key, loadedDictionary, modified,
                    modifiedDateName);
            }

            if (modified)
            {
                SavePatchedDictionaryToPropertyBag(consolidatedTableRow, column, consolidatedDictionary);
            }
        }

        return modified;
    }

    /// <summary>
    ///     Saves the patched dictionary to property bag.
    /// </summary>
    /// <param name="tableRow">The table row.</param>
    /// <param name="column">The column.</param>
    /// <param name="consolidatedDictionary">The consolidated dictionary.</param>
    public static void SavePatchedDictionaryToPropertyBag(this DataRow tableRow, DataColumn? column,
        Dictionary<string, object?> consolidatedDictionary)
    {
        if (column != null)
        {
            tableRow[column.ColumnName] = JsonConvert.SerializeObject(consolidatedDictionary);
        }
    }

    private static bool EnrichConsolidatedTableColumnWithValuesFromLoadedTable(this DataRow consolidatedTableRow,
        DateTime dateTime,
        DataColumn? column, DataRow? loadedEntityTableRow, string propertyBagColumnName, string modifiedDateName)
    {
        if (column?.ColumnName == propertyBagColumnName)
        {
            return consolidatedTableRow.ManagePropertyBagProperties(dateTime, loadedEntityTableRow, column, modifiedDateName);
        }
        else if (column != null &&
                 loadedEntityTableRow != null &&
                 consolidatedTableRow[column.ColumnName].ToString().IsNullOrWhiteSpace() &&
                 loadedEntityTableRow.Table.Columns.Contains(column.ColumnName) &&
                 !loadedEntityTableRow[column.ColumnName].ToString().IsNullOrWhiteSpace())
        {
            consolidatedTableRow[column.ColumnName] = loadedEntityTableRow[column.ColumnName];
            consolidatedTableRow[modifiedDateName] = dateTime;
            return true;
        }

        return false;
    }

    /// <summary>
    ///     Gets the dictionaries from property bags.
    /// </summary>
    /// <param name="tableRow">The table row.</param>
    /// <param name="loadedEntityTableRow">The loaded entity table row.</param>
    /// <param name="column">The column.</param>
    /// <param name="consolidatedDictionary">The consolidated dictionary.</param>
    /// <param name="loadedDictionary">The loaded dictionary.</param>
    private static void GetDictionariesFromPropertyBags(DataRow tableRow, DataRow loadedEntityTableRow,
        DataColumn? column, out Dictionary<string, object?> consolidatedDictionary,
        out Dictionary<string, object?> loadedDictionary)
    {
        if (column != null)
        {
            consolidatedDictionary = JsonConvert.DeserializeObject<Dictionary<string, object?>?>(
                                         tableRow[column.ColumnName].ToString() ?? string.Empty) ??
                                     new Dictionary<string, object?>()?? new Dictionary<string, object?>();
            loadedDictionary = JsonConvert.DeserializeObject<Dictionary<string, object?>?>(
                                   loadedEntityTableRow[column.ColumnName]
                                       .ToString() ?? string.Empty) ??
                               new Dictionary<string, object?>();
            return;
        }

        consolidatedDictionary = new Dictionary<string, object?>();
        loadedDictionary = new Dictionary<string, object?>();
    }

    /// <summary>
    ///     Patches the property if needed.
    /// </summary>
    /// <param name="dateTime">The date time.</param>
    /// <param name="consolidatedDictionary">The consolidated dictionary.</param>
    /// <param name="key">The key.</param>
    /// <param name="loadedDictionary">The loaded dictionary.</param>
    /// <param name="modified">if set to <c>true</c> [modified].</param>
    /// <param name="modifiedDateName">Name of the modified date.</param>
    /// <returns></returns>
    private static bool PatchPropertyIfNeeded(object dateTime, Dictionary<string, object?> consolidatedDictionary,
        string key, Dictionary<string, object?> loadedDictionary, bool modified, string modifiedDateName)
    {
        if ((!consolidatedDictionary.ContainsKey(key) ||
             (consolidatedDictionary[key]?.ToString() ?? string.Empty).IsNullOrWhiteSpace()) &&
            !(loadedDictionary.ContainsKey(key) &&
              (loadedDictionary[key]?.ToString() ?? string.Empty).IsNullOrWhiteSpace()))
        {
            if (!consolidatedDictionary.ContainsKey(key))
            {
                consolidatedDictionary.Add(key, loadedDictionary[key]);
            }
            else
            {
                consolidatedDictionary[key] = loadedDictionary[key];
            }

            consolidatedDictionary[modifiedDateName] = dateTime;
            modified = true;
        }

        return modified;
    }
}