using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.Data;
using Newtonsoft.Json;

namespace PropertyBagLibrary;

public static class DataTableJsonExtension
{
    public static bool ConvertNonMandatoryColumnsToPropertyBag(this DataTable dataTable, 
        string[] mandatoryFields, string propertyBagColumnName, params ColumnDefinition[] 
            additionalColumnsToAdd)
    {
        var columnsToPutInPropertyBag = GetColumnsToPutInPropertyBag(dataTable, mandatoryFields);
        var hasPropertyBag = false;
        if (columnsToPutInPropertyBag.Length > 0)
        {
            AddImplicitMandatoryColumns(dataTable, additionalColumnsToAdd);

            hasPropertyBag = AddPropertyBagIfNeeded(dataTable, propertyBagColumnName, hasPropertyBag);

            for (var rowIndex = 0; rowIndex < dataTable.Rows.Count; rowIndex++)
            {
                ProcessRow(dataTable, propertyBagColumnName, hasPropertyBag, rowIndex, 
                    columnsToPutInPropertyBag);
            }

            try
            {
                RemoveColumnsPutInPropertyBag(dataTable, columnsToPutInPropertyBag, propertyBagColumnName);
            }
            catch
            {
                return false;
            }
        }

        return true;
    }

    private static void AddImplicitMandatoryColumns(DataTable dataTable, ColumnDefinition[] 
        implicitMandatoryColumns)
    {
        foreach (var columnDefinition in implicitMandatoryColumns)
        {
            if (!dataTable.Columns.Contains(columnDefinition.ColumnName))
            {
                dataTable.Columns.Add(columnDefinition.ColumnName, columnDefinition.ColumnType);
            }
        }
    }

    private static bool AddPropertyBagIfNeeded(DataTable dataTable, string propertyBagColumnName, 
        bool hasPropertyBag)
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

    private static DataColumn[] GetColumnsToPutInPropertyBag(DataTable dataTable, 
        string[] mandatoryFields)
    {
        return dataTable.Columns.Cast<DataColumn>().Where(c => 
            !mandatoryFields.Contains(c.ColumnName)).ToArray();
    }

    private static void ProcessRow(DataTable dataTable, string propertyBagColumnName, bool hasPropertyBag, 
        int rowIndex,
        params DataColumn[] columnsToPutInPropertyBag)
    {
        Dictionary<string, object?> dictionary;
        if (hasPropertyBag)
        {
            dictionary = (JsonConvert.DeserializeObject<Dictionary<string, object>>(
                              dataTable.Rows[rowIndex][propertyBagColumnName].ToString()) ??
                          new Dictionary<string, object>())!;
            foreach (var column in columnsToPutInPropertyBag)
            {
                if (!dictionary.ContainsKey(column.ColumnName))
                {
                    dictionary.Add(column.ColumnName, dataTable.Rows[rowIndex][column.ColumnName]);
                }
                else
                {
                    if ((dictionary.ContainsKey(column.ColumnName) && 
                            dictionary[column.ColumnName] == null || 
                            dictionary[column.ColumnName] == DBNull.Value) &&
                        dataTable.Rows[rowIndex][column.ColumnName] != DBNull.Value)
                    {
                        dictionary[column.ColumnName] = dataTable.Rows[rowIndex][column.ColumnName];
                    }
                }
            }
        }
        else
        {
            dictionary = new Dictionary<string, object?>();
            foreach (var column in columnsToPutInPropertyBag)
            {
                var value = dataTable.Rows[rowIndex][column.ColumnName];
                dictionary.Add(column.ColumnName, value);
            }
        }

        dataTable.Rows[rowIndex][propertyBagColumnName] = JsonConvert.SerializeObject(dictionary);
    }

    private static void RemoveColumnsPutInPropertyBag(DataTable dataTable, 
        DataColumn[] columnsToPutInPropertyBag, string propertyBagColumnName)
    {
        foreach (var column in columnsToPutInPropertyBag)
        {
            if (column.ColumnName == propertyBagColumnName)
            {
                continue;
            }
            dataTable.Columns.Remove(column.ColumnName);
        }
    }
}