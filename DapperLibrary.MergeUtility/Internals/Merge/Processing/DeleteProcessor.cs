#if NET461
extern alias ms;
using DataRow = ms::System.Data.DataRow;
using DataTable = ms::System.Data.DataTable;
#else
using DataRow = System.Data.DataRow;
using DataTable = System.Data.DataTable;
#endif
using CoreLibrary.BaseTypes;
using CoreLibrary.StringManipulation;
using DapperLibrary.Extensions;
using DapperLibrary.Merge.Processing.Base;
using DapperLibrary.Merge.Statements;
using DapperLibrary.Model;

namespace DapperLibrary.Merge.Processing;

internal class DeleteProcessor : ProcessorBase<RowDeleteHelper>
{
    public DeleteProcessor(MergeHelperInternal mergeHelper) : base(mergeHelper, m => 
        new RowDeleteHelper(m))
    {
    }

    public override string Operation =>
        nameof(DmlCommandType.Delete);

    protected override string GetFormat(CollectionWrapper<DataRow>? sourceDataTableRows, 
        DataTable? originalTableRow, int rowIndex, bool toUpdate)
    {
        if (originalTableRow != null)
        {
            var collectionWrapper = CollectionWrapper<DataRow>.Create(originalTableRow.Rows);
            {
                if (collectionWrapper != null)
                {
                    var instanceDictionary = collectionWrapper[0].ToInstanceDictionary();
                    if (sourceDataTableRows != null)
                    {
                        var otherInstanceDictionary = sourceDataTableRows[rowIndex].ToInstanceDictionary();
                        if (instanceDictionary != null && otherInstanceDictionary != null)
                        {
                            var format = new
                            {
                                OriginalRow = instanceDictionary,
                                nRowToDelete = otherInstanceDictionary,
                                Differences = instanceDictionary.GetDetailedDifferences(
                                    otherInstanceDictionary),
                                ToUpdate = toUpdate
                            }.FormatAsJson();
                            return format;
                        }
                    }
                }
            }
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