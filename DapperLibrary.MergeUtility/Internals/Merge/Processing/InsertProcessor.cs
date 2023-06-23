using System.Data;
using CoreLibrary.Extensions.StringManipulation;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Internals.Merge.Processing.Base;
using DapperLibrary.Internals.Merge.Statements;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Merge.Processing;

internal class InsertProcessor : ProcessorBase<RowInsertHelper>
{
    public InsertProcessor(MergeHelperInternal mergeHelper) : base(mergeHelper, m => new RowInsertHelper(m))
    {
    }

    public override string Operation =>
        nameof(DmlCommandType.Insert);

    protected override string GetFormat(CollectionWrapper<DataRow> sourceDataTableRows, DataTable originalTableRow,
        int rowIndex, bool toUpdate)
    {
        var formatAsJson = new { RowToInsert = sourceDataTableRows[rowIndex].ToInstanceDictionary() }.FormatAsJson();
        return formatAsJson;
    }

    protected override void IncrementSaved()
    {
        if (MergeHelper.ExecuteSqlImmediately)
        {
            MergeHelper.RowsInserted++;
        }
    }
}