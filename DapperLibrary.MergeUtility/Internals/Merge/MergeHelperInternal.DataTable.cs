#if NET461
extern alias ms;
using DataColumn = ms::System.Data.DataColumn;
using DataRow = ms::System.Data.DataRow;
using DataTable = ms::System.Data.DataTable;
#else
using DataColumn = System.Data.DataColumn;
using DataRow = System.Data.DataRow;
using DataTable = System.Data.DataTable;
#endif
using System;
using System.Collections.Generic;
using System.Linq;
using DapperLibrary.Data.Context;
using DapperLibrary.Data.ToSelectUtility;
using DapperLibrary.Data.Wrappers;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions;
using DapperLibrary.Merge.Base;
using DapperLibrary.Merge.Diffs;
using DapperLibrary.Merge.Work;
using DapperLibrary.Model;

namespace DapperLibrary.Merge;

internal partial class MergeHelperInternal : MergeHelperBase<Tuple<DataRow, int>>, IMergeHelper
{
    private MergeHelperWorker? _dataTableMergeHelperWorker;

    public MergeHelperInternal(IDapperContext database, DataTable? dataTable) : base(database,
        DataTableToSelectUtility.GetInstance(dataTable), new DataTableWrapper(dataTable))
    {
        if (_dataTableMergeHelperWorker != null)
        {
            _dataTableMergeHelperWorker.ProcessRowBeforeSave += OnProcessRowBeforeSave;
        }
    }

    public override void AddEventHandlers(IDapperContext database)
    {
        _dataTableMergeHelperWorker = new MergeHelperWorker(this);
        _dataTableMergeHelperWorker.RowDeleted += InvokeRowDeleted;
        _dataTableMergeHelperWorker.RowInserted += InvokeRowInserted;
        _dataTableMergeHelperWorker.RowUpdated += InvokeRowUpdated;
    }

    public DataTable? GetOriginalTableRow(int rowIndex)
    {
        return _dataTableMergeHelperWorker?.GetOriginalTableRow(rowIndex);
    }

    public int ProcesedDelete(ProcessRowBeforeSaveEventArgs e)
    {
        var dataTableFromSelect = Database.SelectRowByColumnNames(TableName,
            (e.PrimaryKeys??new string[0]).ToDictionary(p => p, p => GetValue(e, p)),
            e.RowWithNewValues.Table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray());
        if (_dataTableMergeHelperWorker != null)
        {
            var onProcesedDelete =
                _dataTableMergeHelperWorker.OnProcesedDelete(e.PrimaryKeys, e.RowIndex, 0, null, true,
                    dataTableFromSelect);
            return onProcesedDelete;
        }

        return 0;
    }

    public int ProcesedInsert(ProcessRowBeforeSaveEventArgs e)
    {
        return _dataTableMergeHelperWorker?.OnProcesedInsert(e.PrimaryKeys, DataTable,
            e.RowIndex, 0, null, true)??0;
    }

    public int ProcesedUpdate(ProcessRowBeforeSaveEventArgs e)
    {
        return _dataTableMergeHelperWorker?.OnProcesedUpdate(e.PrimaryKeys, DataTable,
            e.RowIndex, 0, null, true)??0;
    }

    public event EventHandler<ProcessRowBeforeSaveEventArgs>? ProcessRowBeforeSave;

    public DataTable? GetDiffsTable(DataTable? oldDataTable, string[] primaryKeys, out int modifiedRows)
    {
        return new DiffsHelperInternal(this).GetDiffsTableInternal(oldDataTable, primaryKeys, out modifiedRows);
    }

    public override int Merge(params KeyValuePair<string, object>[] otherFieldValues)
    {
        return Merge(null, otherFieldValues);
    }

    public int Merge(string[]? primaryKeys, params KeyValuePair<string, object>[] otherFieldValues)
    {
        return (DeleteNotExisting
            ? DeleteNonExistingRows()
            : 0) + _dataTableMergeHelperWorker?.Merge(otherFieldValues, primaryKeys)??0;
    }

    public string? DeleteSql
    {
        get => _dataTableMergeHelperWorker?.DeleteSql;
        set
        {
            if (_dataTableMergeHelperWorker != null)
            {
                _dataTableMergeHelperWorker.DeleteSql = value;
            }
        }
    }

    public string? SelectSql
    {
        get => _dataTableMergeHelperWorker?.SelectSql;
        set
        {
            if (_dataTableMergeHelperWorker != null)
            {
                _dataTableMergeHelperWorker.SelectSql = value;
            }
        }
    }

    public string? UpdateSql
    {
        get => _dataTableMergeHelperWorker?.UpdateSql;
        set
        {
            if (_dataTableMergeHelperWorker != null)
            {
                _dataTableMergeHelperWorker.UpdateSql = value;
            }
        }
    }

    public string? InsertSql
    {
        get => _dataTableMergeHelperWorker?.InsertSql;
        set
        {
            if (_dataTableMergeHelperWorker != null)
            {
                _dataTableMergeHelperWorker.InsertSql = value;
            }
        }
    }

    private static object GetValue(ProcessRowBeforeSaveEventArgs e, string p)
    {
        return e.RowWithNewValues[p];
    }

    private void OnProcessRowBeforeSave(object sender, ProcessRowBeforeSaveEventArgs e)
    {
        ProcessRowBeforeSave?.Invoke(this, e);
    }

    public int Merge()
    {
        return new MergeHelperInternal(Database, DataTable).Merge(Database.GetPrimaryKeyColumnNames(DataTable?.TableName).ToArray());
    }

    public int MergeDataTable(params string[]? primaryKeys)
    {
        return new MergeHelperInternal(Database, DataTable).Merge(primaryKeys);
    }
}