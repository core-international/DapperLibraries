#if NET461
extern alias ms;
using DataRow = ms::System.Data.DataRow;
using DataTable = ms::System.Data.DataTable;
#else
using DataRow = System.Data.DataRow;
using DataTable = System.Data.DataTable;
#endif
using System;
using CoreLibrary.StringManipulation;
using DapperLibrary.Extensions;
using DapperLibrary.Merge.Processing.Base;
using DapperLibrary.Merge.Statements;
using DapperLibrary.Model;

namespace DapperLibrary.Merge.Processing;

internal class InsertProcessor : ProcessorBase<RowInsertHelper>
{
    public InsertProcessor(MergeHelperInternal mergeHelper) : base(mergeHelper, m => 
        new RowInsertHelper(m))
    {
    }

    public override string Operation =>
        nameof(DmlCommandType.Insert);

    protected override string GetFormat(CollectionWrapper<DataRow>? sourceDataTableRows, 
        DataTable? originalTableRow, int rowIndex, bool toUpdate)
    {
        if (sourceDataTableRows != null)
        {
            var formatAsJson = new { RowToInsert = sourceDataTableRows[rowIndex].
                ToInstanceDictionary() }.FormatAsJson();
            return formatAsJson;
        }
        return String.Empty;
    }

    protected override void IncrementSaved()
    {
        if (MergeHelper.ExecuteSqlImmediately)
        {
            MergeHelper.RowsInserted++;
        }
    }
}