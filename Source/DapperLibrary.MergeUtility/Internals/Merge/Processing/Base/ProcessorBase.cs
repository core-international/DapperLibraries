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
#if !NET35
using DapperLibrary.Merge.Dump;
#endif
using DapperLibrary.Merge.Statements.Base;
using DapperLibrary.Model;
using ILogger = Microsoft.Extensions.Logging.ILogger;
using System.Diagnostics;
using DapperLibrary.Factory;

namespace DapperLibrary.Merge.Processing.Base;

internal abstract class ProcessorBase<TRowHelper>
    where TRowHelper : RowHelperBase
{
    protected ILogger? Logger;

    public MergeHelperInternal MergeHelper;

    public TRowHelper RowHelper;

    protected ProcessorBase(MergeHelperInternal mergeHelper, Func<MergeHelperInternal, TRowHelper> construct)
    {
        MergeHelper = mergeHelper;
        RowHelper = construct.Invoke(mergeHelper);
        Logger = ((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger();
    }

    public abstract string Operation { get; }

    public bool ProcessRow(ProcessDataRowBeforeSave? processRowBeforeSave, string[]? primaryKeys,
        CollectionWrapper<DataRow>? sourceDataTableRows,
        CollectionByName<DataColumn>? sourceDataTableColumns,
        DataTable? originalTableRow, int rowIndex,
        Dictionary<string, bool>? allowDbNulls, KeyValuePair<string, object>[]? otherFieldValues,
        string[]? columnNames, DmlCommandType commandType, ref string? commandText, ref int processedRows,
        out KeyValuePair<string, object>[]? columnValues, bool isForced)
    {
        var toUpdate = isForced || RowHelper.ToUpdate(sourceDataTableColumns, originalTableRow, 
            sourceDataTableRows, rowIndex, allowDbNulls);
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
            if (sourceDataTableRows != null && originalTableRow != null)
            {
                var updateFromDataRowInternal = RowHelper.ProcessFromDataRow(sourceDataTableRows[rowIndex],
                    originalTableRow.Rows.Cast<DataRow>().FirstOrDefault(), rowIndex, processRowBeforeSave,
                    otherFieldValues, ref primaryKeys, ref columnsUsedInWhere, ref offset, ref commandText, 
                    commandType, out columnValues);
                MergeHelper.Offset = MergeHelper.Values.Count;
                processRow = ProcessResult(sourceDataTableRows, rowIndex, ref processedRows, 
                    updateFromDataRowInternal, MergeHelper.ExecuteSqlImmediately);
            }
        }
        else
        {
            processedRows++;
        }

        return processRow;
    }

    protected abstract string GetFormat(CollectionWrapper<DataRow>? sourceDataTableRows, 
        DataTable? originalTableRow, int rowIndex, bool toUpdate);

    protected abstract void IncrementSaved();

    protected void LogData(CollectionWrapper<DataRow>? sourceDataTableRows, DataTable? originalTableRow,
        int rowIndex, bool toUpdate, string format)
    {
        var logger = ((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger();
        if (logger?.IsEnabled(Microsoft.Extensions.Logging.LogLevel.Debug) ?? false)
        {
            (logger as System.Diagnostics.ILogger ?? new Logging.DapperLogger(((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger())).Log(DiagnosticLevel.Debug,
                null, format, null);
        }
    }

    protected void LogFailure(CollectionWrapper<DataRow>? sourceDataTableRows, int rowIndex, string operation)
    {
#if !NET35
        if (sourceDataTableRows != null)
        {
            DumperInternal.Instance.LogDataTableCurrentRowInternal(sourceDataTableRows[rowIndex], 
                MergeHelper.TableName, $"Unable to {operation} the Row: ");
        }

        (((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger() as System.Diagnostics.ILogger)?.Error(Environment.CurrentDirectory);
#else
        (((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger() as System.Diagnostics.ILogger)?.Error("Failure");
#endif
    }

    protected bool ProcessResult(CollectionWrapper<DataRow>? sourceDataTableRows, int rowIndex, 
        ref int savedRows, int saved, bool processResult)
    {
        if (saved > 0)
        {
            IncrementSaved();
            savedRows++;
            if (sourceDataTableRows != null)
            {
                RowHelper.InvokeRowModified(sourceDataTableRows[rowIndex], rowIndex);
            }

            return processResult;
        }

        LogFailure(sourceDataTableRows, rowIndex, Operation);

        return false;
    }
}