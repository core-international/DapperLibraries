using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CoreLibrary.Utility.Conversion;

namespace DapperLibrary;

public static class DataTableHelper
{
    extension(DataRow dataRow)
    {
        public DataTable CreateDataTableFromRow()
        {
            var dataTable = dataRow.Table.Clone();
            var sourceRow = DoClone(dataRow, dataTable);
            dataTable.Rows.Add(sourceRow);
            return dataTable;
        }

        public DataRow DoClone(DataTable? dataTable)
        {
            var newRow = (dataTable ?? dataRow.Table).NewRow();
            newRow.ItemArray = dataRow.ItemArray.Clone() as object[] ?? new object[0];
            return newRow;
        }
    }

    public static IEnumerable<DataRow>? FindRowsByTablePrimaryKeyValues(this DataTable? dataTable, 
        DataRow? dataRowWithValues, DataColumn[]? primaryKeyColumns)
    {
        if ((primaryKeyColumns?.Length ?? 0) == 0)
        {
            return dataTable?.Rows.Cast<DataRow>();
        }

        if (dataRowWithValues == null || (primaryKeyColumns?.Length ?? 0) == 0)
        {
            return null;
        }

        var rows = dataTable?.Rows.Cast<DataRow>().Where(r =>
        {
            if (primaryKeyColumns != null)
            {
                foreach (var dataColumn in primaryKeyColumns)
                {
                    var columnName = dataColumn.ColumnName;
                    var dataRowWithValue = dataRowWithValues[columnName] == DBNull.Value
                        ? string.Empty
                        : dataRowWithValues[columnName];
                    var valueToCompare = r[columnName] == DBNull.Value ? string.Empty : r[columnName];
                    if (DbConvertUtility.Instance.Compare(dataTable.Columns[columnName].DataType, 
                            false, dataRowWithValue, valueToCompare) != 0)
                    {
                        return false;
                    }
                }
            }

            return true;
        }).ToArray();
        return rows;
    }

    public static DataRow ToDataRow<T>(this T item)
    {
        var properties = typeof(T).GetProperties();
        var table = new DataTable();
        foreach (var prop in properties.Where(p =>
                     p.CanRead &&
                     p.CanWrite))
        {
            table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
        }

        var row = table.NewRow();
        foreach (var prop in properties)
        {
            row[prop.Name] = prop.GetValue(item, new object[0]) ?? DBNull.Value;
        }

        return row;
    }

    public static DataTable ToDataTable<T>(IEnumerable data)
    {
        var properties = typeof(T).GetProperties();
        var table = new DataTable();
        foreach (var prop in properties.Where(p =>
                     p.CanRead))
        {
            table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
        }

        foreach (var item in data)
        {
            var row = table.NewRow();
            foreach (var prop in properties)
            {
                row[prop.Name] = prop.GetValue(item, new object[0]) ?? DBNull.Value;
            }

            table.Rows.Add(row);
        }

        return table;
    }
}