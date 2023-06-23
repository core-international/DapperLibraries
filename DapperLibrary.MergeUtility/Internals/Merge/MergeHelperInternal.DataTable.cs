using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals.Data.ToSelectUtility;
using DapperLibrary.Internals.Data.Wrappers;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Internals.Merge.Base;
using DapperLibrary.Internals.Merge.Diffs;
using DapperLibrary.Internals.Merge.Work;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Merge;

internal partial class MergeHelperInternal : MergeHelperBase<Tuple<DataRow, int>>, IMergeHelper
{
    private MergeHelperWorker _dataTableMergeHelperWorker;

    public MergeHelperInternal(DapperContext database, DataTable dataTable) : base((DapperContext) database,
        DataTableToSelectUtility.GetInstance(dataTable), new DataTableWrapper(dataTable))
    {
        _dataTableMergeHelperWorker.ProcessRowBeforeSave += OnProcessRowBeforeSave;
    }

    public override void AddEventHandlers(DapperContext database)
    {
        _dataTableMergeHelperWorker = new MergeHelperWorker(this);
        _dataTableMergeHelperWorker.RowDeleted += InvokeRowDeleted;
        _dataTableMergeHelperWorker.RowInserted += InvokeRowInserted;
        _dataTableMergeHelperWorker.RowUpdated += InvokeRowUpdated;
    }

    public DataTable GetOriginalTableRow(int rowIndex)
    {
        return _dataTableMergeHelperWorker.GetOriginalTableRow(rowIndex);
    }

    public int ProcesedDelete(ProcessRowBeforeSaveEventArgs e)
    {
        var dataTableFromSelect = Database.SelectRowByColumnNames(TableName,
            e.PrimaryKeys.ToDictionary(p => p, p => GetValue(e, p)),
            e.RowWithNewValues.Table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray());
        var onProcesedDelete =
            _dataTableMergeHelperWorker.OnProcesedDelete(e.PrimaryKeys, e.RowIndex, 0, null, true,
                dataTableFromSelect);
        return onProcesedDelete;
    }

    public int ProcesedInsert(ProcessRowBeforeSaveEventArgs e)
    {
        return _dataTableMergeHelperWorker.OnProcesedInsert(e.PrimaryKeys, DataTable,
            e.RowIndex, 0, null, true);
    }

    public int ProcesedUpdate(ProcessRowBeforeSaveEventArgs e)
    {
        return _dataTableMergeHelperWorker.OnProcesedUpdate(e.PrimaryKeys, DataTable,
            e.RowIndex, 0, null, true);
    }

    public event EventHandler<ProcessRowBeforeSaveEventArgs> ProcessRowBeforeSave;

    public DataTable GetDiffsTable(DataTable oldDataTable, string[] primaryKeys, out int modifiedRows)
    {
        return new DiffsHelperInternal(this).GetDiffsTableInternal(oldDataTable, primaryKeys, out modifiedRows);
    }

    public override int Merge(params KeyValuePair<string, object>[] otherFieldValues)
    {
        return Merge(null, otherFieldValues);
    }

    public int Merge(string[] primaryKeys, params KeyValuePair<string, object>[] otherFieldValues)
    {
        return (DeleteNotExisting
            ? DeleteNonExistingRows()
            : 0) + _dataTableMergeHelperWorker.Merge(otherFieldValues, primaryKeys);
    }

    public string DeleteSql
    {
        get => _dataTableMergeHelperWorker.DeleteSql;
        set => _dataTableMergeHelperWorker.DeleteSql = value;
    }

    public string SelectSql
    {
        get => _dataTableMergeHelperWorker.SelectSql;
        set => _dataTableMergeHelperWorker.SelectSql = value;
    }

    public string UpdateSql
    {
        get => _dataTableMergeHelperWorker.UpdateSql;
        set => _dataTableMergeHelperWorker.UpdateSql = value;
    }

    public string InsertSql
    {
        get => _dataTableMergeHelperWorker.InsertSql;
        set => _dataTableMergeHelperWorker.InsertSql = value;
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
        return new MergeHelperInternal(Database, DataTable).Merge(Database.GetPrimaryKeyColumnNames(DataTable.TableName).ToArray());
    }

    public int MergeDataTable(params string[] primaryKeys)
    {
        return new MergeHelperInternal(Database, DataTable).Merge(primaryKeys);
    }
}