using System.Data;
using CoreLibrary.Extensions.BaseTypes;
using CoreLibrary.Extensions.StringManipulation;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Internals.Merge.Processing.Base;
using DapperLibrary.Internals.Merge.Statements;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Merge.Processing;

internal class UpdateProcessor : ProcessorBase<RowUpdateHelper>
{
    public UpdateProcessor(MergeHelperInternal mergeHelper) : base(mergeHelper, m => new RowUpdateHelper(m))
    {
    }

    public override string Operation =>
        nameof(DmlCommandType.Update);

    protected override string GetFormat(CollectionWrapper<DataRow> sourceDataTableRows, DataTable originalTableRow,
        int rowIndex, bool toUpdate)
    {
        var collectionWrapper = CollectionWrapper<DataRow>.Create(originalTableRow.Rows);
        var instanceDictionary = collectionWrapper[0].ToInstanceDictionary();
        var otherInstanceDictionary = sourceDataTableRows[rowIndex].ToInstanceDictionary();
        var format = new
        {
            OriginalRow = instanceDictionary,
            RowToMerge = otherInstanceDictionary,
            Differences = instanceDictionary.GetDetailedDifferences(otherInstanceDictionary),
            ToUpdate = toUpdate
        }.FormatAsJson();
        return format;
    }

    protected override void IncrementSaved()
    {
        if (MergeHelper.ExecuteSqlImmediately)
        {
            MergeHelper.RowsUpdated++;
        }
    }
}