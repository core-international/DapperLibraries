using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CoreLibrary.Interfaces.Logging;
using CoreLibrary.Logging;
using CoreLibrary.Model.Enums.Logging;
using DapperLibrary.Internals.Merge.Dump;
using DapperLibrary.Internals.Merge.Statements.Base;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Merge.Processing.Base;

internal abstract class ProcessorBase<TRowHelper>
    where TRowHelper : RowHelperBase
{
    protected ILogger Logger;

    public MergeHelperInternal MergeHelper;

    public TRowHelper RowHelper;

    protected ProcessorBase(MergeHelperInternal mergeHelper, Func<MergeHelperInternal, TRowHelper> construct)
    {
        MergeHelper = mergeHelper;
        RowHelper = construct.Invoke(mergeHelper);
        Logger = LoggerFactory.Instance.GetLogger();
    }

    public abstract string Operation { get; }

    public bool ProcessRow(ProcessDataRowBeforeSave processRowBeforeSave, string[] primaryKeys,
        CollectionWrapper<DataRow> sourceDataTableRows,
        CollectionWrapperByName<DataColumn> sourceDataTableColumns,
        DataTable originalTableRow, int rowIndex,
        Dictionary<string, bool> allowDbNulls, KeyValuePair<string, object>[] otherFieldValues,
        string[] columnNames, DmlCommandType commandType, ref string commandText, ref int processedRows,
        out KeyValuePair<string, object>[] columnValues, bool isForced)
    {
        var toUpdate = isForced || RowHelper.ToUpdate(sourceDataTableColumns, originalTableRow, sourceDataTableRows,
            rowIndex, allowDbNulls);
        var format = GetFormat(sourceDataTableRows, originalTableRow, rowIndex, toUpdate);
        if (!string.IsNullOrEmpty(format))
        {
            LogData(sourceDataTableRows, originalTableRow, rowIndex, toUpdate,
                format);
        }

        var processRow = false;
        columnValues = null;
        var mergeHelperOffset = MergeHelper.Offset;
        var offset = mergeHelperOffset;
        var columnsUsedInWhere = columnNames;
        if (toUpdate)
        {
            var updateFromDataRowInternal = RowHelper.ProcessFromDataRow(sourceDataTableRows[rowIndex],
                originalTableRow.Rows.Cast<DataRow>().FirstOrDefault(), rowIndex, processRowBeforeSave,
                otherFieldValues,
                ref primaryKeys, ref columnsUsedInWhere, ref offset, ref commandText, commandType,
                out columnValues);
            MergeHelper.Offset = MergeHelper.Values.Count;
            processRow = ProcessResult(sourceDataTableRows, rowIndex, ref processedRows, updateFromDataRowInternal,
                MergeHelper.ExecuteSqlImmediately);
        }
        else
        {
            processedRows++;
        }

        return processRow;
    }

    protected abstract string GetFormat(CollectionWrapper<DataRow> sourceDataTableRows, DataTable originalTableRow,
        int rowIndex, bool toUpdate);

    protected abstract void IncrementSaved();

    protected void LogData(CollectionWrapper<DataRow> sourceDataTableRows, DataTable originalTableRow,
        int rowIndex, bool toUpdate, string format)
    {
        if (Logger.MinimumLoggingLevel >= LoggingLevel.Debug)
        {
            Logger.Debug(format);
        }
    }

    protected void LogFailure(CollectionWrapper<DataRow> sourceDataTableRows, int rowIndex, string operation)
    {
#if !NET35
            DumperInternal.Instance.LogDataTableCurrentRowInternal(sourceDataTableRows[rowIndex], MergeHelper.TableName,
                $"Unable to {operation} the Row: ");
            LoggerFactory.Instance.GetLogger().Error(Environment.CurrentDirectory);
#else
        LoggerFactory.Instance.GetLogger().Error("Failure");
#endif
    }

    protected bool ProcessResult(CollectionWrapper<DataRow> sourceDataTableRows, int rowIndex, ref int savedRows,
        int saved, bool processResult)
    {
        if (saved > 0)
        {
            IncrementSaved();
            savedRows++;
            RowHelper.InvokeRowModified(sourceDataTableRows[rowIndex], rowIndex);
            return processResult;
        }

        LogFailure(sourceDataTableRows, rowIndex, Operation);

        return false;
    }
}