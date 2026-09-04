using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ConfigurationLibrary.Arguments;
using CoreLibrary.Logging;
using CoreLibrary.Utility.Conversion;

namespace DapperLibrary;

public class PivotInternal : IPivot
{
    private List<string>? _list;

    public string? CountColumnName { get; } = ArgumentGetter.Instance["CountColumnName", "Count"];

    public DataTable? Pivot(DataTable? sourceDatatable,
        Dictionary<string, string[]>? columnsWithDataToPivot,
        params string[] columnsAsPivotPrimaryKey)
    {
        try
        {
            var pivotDataTable = InitializePivotDataTable(sourceDatatable, columnsWithDataToPivot, 
                columnsAsPivotPrimaryKey, out var primaryKeys);

            if (sourceDatatable != null)
            {
                for (var i = 0; i < sourceDatatable.Rows.Count; i++)
                {
                    var dataRow = sourceDatatable.Rows[i];
                    var rowsByTablePrimaryKeyValues =
                        pivotDataTable.FindRowsByTablePrimaryKeyValues(dataRow, pivotDataTable?.PrimaryKey);
                    DataRow? newRow;
                    if (!(rowsByTablePrimaryKeyValues?.Any() ?? false))
                    {
                        newRow = GetNewRowAndSetPrimaryKeyValues(pivotDataTable, primaryKeys, dataRow);
                        if (newRow != null)
                        {
                            pivotDataTable?.Rows.Add(newRow);
                        }
                    }
                    else
                    {
                        newRow = rowsByTablePrimaryKeyValues.First();
                    }

                    if (newRow != null)
                    {
                        SetNonPrimaryKeyFieldValues(dataRow, newRow, columnsWithDataToPivot);
                    }
                }
            }

            return pivotDataTable;
        }
        catch (Exception ex)
        {
            LoggerFactory.Instance.GetLogger().Error(ex);
            return null;
        }
    }

    private DataTable? InitializePivotDataTable(DataTable? sourceDatatable,
        Dictionary<string, string[]>? columnsWithDataToPivot,
        string[] columnsAsPivotPrimaryKey, out List<DataColumn> primaryKeys)
    {
        var isCount = columnsWithDataToPivot == null;
        var pivotDataTable = GetInitialPivotTable(sourceDatatable, columnsAsPivotPrimaryKey, out primaryKeys);
        if (isCount)
        {
            var columnName = CountColumnName;
            while (columnName != null && pivotDataTable.Columns.Contains(columnName))
            {
                columnName = $"${columnName}";
            }
            pivotDataTable.Columns.Add(columnName, typeof(int));
            return pivotDataTable;
        }

        if (sourceDatatable != null)
        {
            for (var i = 0; i < sourceDatatable.Rows.Count; i++)
            {
                var dataRow = sourceDatatable.Rows[i];
                for (var index = 0; index < dataRow.ItemArray.Length; index++)
                {
                    if (pivotDataTable != null &&
                        (pivotDataTable.Columns.Contains(sourceDatatable.Columns[index].ColumnName) ||
                         IsColumnWithValues(columnsWithDataToPivot, sourceDatatable.Columns[index].ColumnName)))
                    {
                        continue;
                    }

                    var o = DbConvert.Instance.ToString(dataRow.ItemArray[index]) ?? string.Empty;
                    if (pivotDataTable != null && !pivotDataTable.Columns.Contains(o))
                    {
                        pivotDataTable.Columns.Add(o);
                    }
                }
            }
        }

        return pivotDataTable;
    }

    private bool ContainsKey(Dictionary<string, string[]>? columnsWithDataToPivot, string columnName)
    {
        return columnsWithDataToPivot != null && columnsWithDataToPivot.ContainsKey(columnName);
    }

    private DataTable GetInitialPivotTable(DataTable? sourceDatatable, string[] columnsWithDataToPivot,
        out List<DataColumn> primaryKeys)
    {
        primaryKeys = new List<DataColumn>();
        var pivotDatatable = new DataTable();

        if (sourceDatatable != null)
        {
            foreach (DataColumn dataColumn in sourceDatatable.Columns)
            {
                if (columnsWithDataToPivot.Contains(dataColumn.ColumnName))
                {
                    primaryKeys.Add(pivotDatatable.Columns.Add(dataColumn.ColumnName, dataColumn.DataType));
                    var column = primaryKeys.FirstOrDefault(c => c.ColumnName == 
                                                                 dataColumn.ColumnName);
                    column?.AllowDBNull = false;
                }
            }
        }

        pivotDatatable.PrimaryKey = pivotDatatable.Columns.Cast<DataColumn>().ToArray();
        return pivotDatatable;
    }

    private DataRow? GetNewRowAndSetPrimaryKeyValues(DataTable? pivotDatatable, List<DataColumn> primaryKeys,
        DataRow dataRow)
    {
        if (pivotDatatable != null)
        {
            var newRow = pivotDatatable.NewRow();
            foreach (var primaryKey in primaryKeys)
            {
                newRow[primaryKey.ColumnName] =
                    dataRow[primaryKey.ColumnName] == null || dataRow[primaryKey.ColumnName] == DBNull.Value
                        ? pivotDatatable.Columns[primaryKey.ColumnName].DataType == 
                          typeof(string) ? string.Empty :
                            pivotDatatable.Columns[primaryKey.ColumnName].DataType.GetDefaultValue()
                        : dataRow[primaryKey.ColumnName];
            }

            return newRow;
        }

        return null;
    }

    private IEnumerable<string>? GetValues(Dictionary<string, string[]>? columnsWithValues)
    {
        if (_list != null)
        {
            return _list;
        }

        _list = new List<string>();
        if (columnsWithValues != null)
        {
            foreach (var key in columnsWithValues.Keys)
            {
                _list.AddRange(columnsWithValues[key]);
            }
        }

        return _list;
    }

    private bool IsColumnWithValues(Dictionary<string, string[]>? columnsWithValues, string columnName)
    {
        return columnsWithValues != null && (
            (GetValues(columnsWithValues)?.Any(c => columnName == c) ?? false) ||
            ContainsKey(columnsWithValues, "*") && columnsWithValues["*"].Any(c => 
                columnName == c)
        );
    }

    private void SetNonPrimaryKeyFieldValues(DataRow dataRow,
        DataRow newRow, Dictionary<string, string[]>? columnsWithValues)
    {
        var sourceDatatable = dataRow.Table;
        var pivotDatatable = newRow.Table;
        if (columnsWithValues != null)
        {
            for (var index = 0; index < dataRow.ItemArray.Length; index++)
            {
                if (pivotDatatable.Columns.Contains(sourceDatatable.Columns[index].ColumnName) ||
                    IsColumnWithValues(columnsWithValues, sourceDatatable.Columns[index].ColumnName))
                {
                    continue;
                }

                var columnName = DbConvert.Instance.ToString(dataRow.ItemArray[index]) ?? string.Empty;
                var list = !columnsWithValues.ContainsKey(dataRow.Table.Columns[index].ColumnName)
                    ? new List<object>()
                    : columnsWithValues[dataRow.Table.Columns[index].ColumnName].Select(n => dataRow[n]).ToList();
                if (columnsWithValues.TryGetValue("*", out var value))
                {
                    list.AddRange(!columnsWithValues.ContainsKey("*")
                        ? new List<object>()
                        : value.Select(columnWithValue => dataRow[columnWithValue]));
                }

                newRow[columnName] = columnsWithValues.Count == 0 || list.Count == 0
                    ? DbConvert.Instance.ToInt32(newRow[columnName]) + 1
                    : string.Join(" - ", list.Select(n => n?.ToString())
                        .ToArray());
            }
        }
        else
        {
            newRow[pivotDatatable.Columns.Count-1] = DbConvert.Instance.ToInt32(
                newRow[pivotDatatable.Columns.Count - 1]) + 1;
        }
    }
}