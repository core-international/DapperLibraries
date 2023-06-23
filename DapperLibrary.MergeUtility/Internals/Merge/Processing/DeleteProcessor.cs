using System.Data;
using CoreLibrary.Extensions.BaseTypes;
using CoreLibrary.Extensions.StringManipulation;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Internals.Merge.Processing.Base;
using DapperLibrary.Internals.Merge.Statements;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Merge.Processing;

internal class DeleteProcessor : ProcessorBase<RowDeleteHelper>
{
    public DeleteProcessor(MergeHelperInternal mergeHelper) : base(mergeHelper, m => new RowDeleteHelper(m))
    {
    }

    public override string Operation =>
        nameof(DmlCommandType.Delete);

    protected override string GetFormat(CollectionWrapper<DataRow> sourceDataTableRows, DataTable originalTableRow,
        int rowIndex, bool toUpdate)
    {
        var collectionWrapper = CollectionWrapper<DataRow>.Create(originalTableRow?.Rows);
        if (collectionWrapper != null)
        {
            var instanceDictionary = collectionWrapper[0].ToInstanceDictionary();
            var otherInstanceDictionary = sourceDataTableRows[rowIndex].ToInstanceDictionary();
            var format = new
            {
                OriginalRow = instanceDictionary,
                nRowToDelete = otherInstanceDictionary,
                Differences = instanceDictionary.GetDetailedDifferences(otherInstanceDictionary),
                ToUpdate = toUpdate
            }.FormatAsJson();
            return format;
        }

        return string.Empty;
    }

    protected override void IncrementSaved()
    {
        if (MergeHelper.ExecuteSqlImmediately)
        {
            MergeHelper.RowsDeleted++;
        }
    }
}