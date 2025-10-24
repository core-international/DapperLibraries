#if NET461
extern alias ms;
using DataColumn = ms::System.Data.DataColumn;
using DataRow = ms::System.Data.DataRow;
using DataRowState = ms::System.Data.DataRowState;
using DataTable = ms::System.Data.DataTable;
using DbParameter = ms::System.Data.Common.DbParameter;
#else
using DataColumn = System.Data.DataColumn;
using DataRow = System.Data.DataRow;
using DataRowState = System.Data.DataRowState;
using DataTable = System.Data.DataTable;
using DbParameter = System.Data.Common.DbParameter;
#endif
using System;
using System.Collections.Generic;
using DapperLibrary.Merge.Base;
using DapperLibrary.Merge.Processing;
using DapperLibrary.Model;

namespace DapperLibrary.Merge.Work;

internal partial class MergeHelperWorker : MergeHelperEventBase<Tuple<DataRow, int>>
{
    private readonly MergeHelperInternal _mergeHelper;

    private string[]? _columnNames;

    private DeleteProcessor? _deleteProcessor;

    private string? _deleteSql;

    private string[]? _fieldNames;

    private Type[]? _fieldTypes;

    private InsertProcessor? _insertProcessor;

    private string? _insertSql;

    private KeyValuePair<string, object>[]? _otherFieldValues;

    private string[]? _primaryKeys;

    private string? _selectSql;

    private CollectionWrapperByName<DataColumn>? _sourceDataTableColumns;

    private CollectionWrapper<DataRow>? _sourceDataTableRows;

    private UpdateProcessor? _updateProcessor;

    private string? _updateSql;

    public Dictionary<string, bool>? AllowDbNulls;

    public MergeHelperWorker(MergeHelperInternal parent)
    {
        _mergeHelper = parent;
    }

    public CollectionWrapper<DataRow>? SourceDataTableRows
    {
        get => _sourceDataTableRows;
        set => _sourceDataTableRows = value;
    }

    public string? DeleteSql
    {
        get => _deleteSql;
        set => _deleteSql = value;
    }

    public string? SelectSql
    {
        get => _selectSql;
        set => _selectSql = value;
    }

    public string? UpdateSql
    {
        get => _updateSql;
        set => _updateSql = value;
    }

    public string? InsertSql
    {
        get => _insertSql;
        set => _insertSql = value;
    }

    public DataTable? GetOriginalTableRow(int rowIndex)
    {
        var originalTableRow = GetOriginalTableRow(_mergeHelper.Database, _mergeHelper.TableName,
            rowIndex, _primaryKeys, _fieldNames, _fieldTypes, _otherFieldValues, SourceDataTableRows,
            ref _selectSql);
        return originalTableRow;
    }

    public int Merge(
        KeyValuePair<string, object>[] otherFieldValues, string[]? primaryKeys)
    {
        InitializeMerge(ref primaryKeys, out var sourceDataTable, out _sourceDataTableRows,
            out _sourceDataTableColumns, out var processedRows, out _fieldNames,
            out _fieldTypes, out AllowDbNulls, out _columnNames);
        _primaryKeys = primaryKeys;

        _deleteProcessor = new DeleteProcessor(_mergeHelper);
        _updateProcessor = new UpdateProcessor(_mergeHelper);
        _insertProcessor = new InsertProcessor(_mergeHelper);

        _otherFieldValues = otherFieldValues;
        for (var rowIndex = 0; rowIndex < SourceDataTableRows?.Count; rowIndex++)
        {
            var originalTableRow = GetOriginalTableRow(rowIndex);

            if ((originalTableRow?.Rows.Count??0) > 0)
            {
                processedRows = OnProcesedUpdate(primaryKeys,
                    originalTableRow, rowIndex, processedRows,
                    OnProcessRowBeforeSave, false);
            }
            else
            {
                processedRows = OnProcesedInsert(primaryKeys, originalTableRow, rowIndex,
                    processedRows,
                    OnProcessRowBeforeSave, false);
            }
        }

        var sourceDataTableDeletedRows =
            CollectionWrapper<DataRow>.Create(sourceDataTable?.GetChanges(DataRowState.Deleted)?.Rows);
        for (var index = 0; sourceDataTableDeletedRows != null && index < sourceDataTableDeletedRows.Count; index++)
        {
            processedRows = OnProcesedDelete(primaryKeys, index,
                processedRows,
                OnProcessRowBeforeSave, false, null);
        }

        if (SourceDataTableRows?.Count != processedRows)
        {
            var dapperContextException = new DapperContextException($"Saved {processedRows} of {SourceDataTableRows?.Count??0} rows."); 
            if (_mergeHelper.Database.ThrowExceptions)
            {
                throw dapperContextException;
            }

            _mergeHelper.Database.Exception = dapperContextException;
        }

        return processedRows;
    }

    public int OnProcesedDelete(string[]? primaryKeys,
        int index,
        int procesedRows,
        ProcessDataRowBeforeSave? processDataRowBeforeSave, bool isForced, DataTable? originalTableRow)
    {
        _deleteProcessor?.ProcessRow(processDataRowBeforeSave, primaryKeys, SourceDataTableRows,
            _sourceDataTableColumns, originalTableRow,
            index, AllowDbNulls, _otherFieldValues, _columnNames, DmlCommandType.Delete, ref _deleteSql,
            ref procesedRows,
            out _, isForced);
        return procesedRows;
    }

    public int OnProcesedInsert(string[]? primaryKeys,
        DataTable? originalTableRow,
        int rowIndex, int procesedRows,
        ProcessDataRowBeforeSave? processDataRowBeforeSave, bool isForced)
    {
        _insertProcessor?.ProcessRow(processDataRowBeforeSave,
            primaryKeys, SourceDataTableRows, _sourceDataTableColumns, originalTableRow,
            rowIndex, AllowDbNulls, _otherFieldValues, _columnNames, DmlCommandType.Insert, ref _insertSql,
            ref procesedRows,
            out _, isForced);
        return procesedRows;
    }

    public int OnProcesedUpdate(string[]? primaryKeys,
        DataTable? originalTableRow,
        int rowIndex, int procesedRows,
        ProcessDataRowBeforeSave? processDataRowBeforeSave, bool isForced)
    {
        _updateProcessor?.ProcessRow(processDataRowBeforeSave,
            primaryKeys, SourceDataTableRows, _sourceDataTableColumns, originalTableRow,
            rowIndex, AllowDbNulls, _otherFieldValues, _columnNames, DmlCommandType.Update, ref _updateSql,
            ref procesedRows,
            out _, isForced);
        return procesedRows;
    }

    public event EventHandler<ProcessRowBeforeSaveEventArgs>? ProcessRowBeforeSave;

    private bool OnProcessRowBeforeSave(DataRow sourceDataReader, DbParameter[]? fieldValues, string? tableName,
        DmlCommandType commandType, int rowIndex, string[]? primaryKeys)
    {
        var processRowBeforeSaveEventArgs = new ProcessRowBeforeSaveEventArgs(sourceDataReader, fieldValues,
            tableName, commandType, rowIndex,
            primaryKeys);
        ProcessRowBeforeSave?.Invoke(this,
            processRowBeforeSaveEventArgs);
        return processRowBeforeSaveEventArgs.Cancel;
    }
}