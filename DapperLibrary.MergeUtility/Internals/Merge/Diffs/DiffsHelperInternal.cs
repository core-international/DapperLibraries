#if NET461
extern alias ms;
using DataColumn = ms::System.Data.DataColumn;
using DataRelation = ms::System.Data.DataRelation;
using DataRow = ms::System.Data.DataRow;
using DataSet = ms::System.Data.DataSet;
using DataTable = ms::System.Data.DataTable;
#else
using DataColumn = System.Data.DataColumn;
using DataRelation = System.Data.DataRelation;
using DataRow = System.Data.DataRow;
using DataSet = System.Data.DataSet;
using DataTable = System.Data.DataTable;
#endif
using System;

namespace DapperLibrary.Merge.Diffs;

internal class DiffsHelperInternal
{
    private readonly MergeHelperInternal _mergeHelper;

    public DiffsHelperInternal(MergeHelperInternal mergeHelper)
    {
        _mergeHelper = mergeHelper;
    }

    public DataTable? GetDiffsTableInternal(DataTable? oldTable, string[] primaryKeys, out int modifiedRows)
    {
        var actualTable = _mergeHelper.TableNameWrapper.DataTable;
        if (actualTable != null)
        {
            actualTable.TableName = "ActualTable";
            if (oldTable != null)
            {
                oldTable.TableName = "OldTable";
                if (actualTable.DataSet != null)
                {
                    actualTable.DataSet.Tables.Remove(actualTable);
                }

                if (oldTable.DataSet != null)
                {
                    oldTable.DataSet.Relations.Clear();
                    oldTable.DataSet.Tables.Remove(oldTable);
                }

                var mergedTable = new DataTable("MergedTable");
                using (var dataSetContainingMerge = new DataSet())
                {
                    dataSetContainingMerge.Tables.Add(actualTable);
                    dataSetContainingMerge.Tables.Add(oldTable);
                    InitializeColumnsForFirstRelationship(actualTable, oldTable, dataSetContainingMerge,
                        out var actualTableColumns, out var oldTableColumns);
                    var r = new DataRelation("CatchEquals", actualTableColumns, oldTableColumns, false);
                    CreateMergeTable(actualTable, mergedTable, dataSetContainingMerge, r);
                    InitializeColumsForRelationship(actualTable, oldTable, primaryKeys,
                        out var actualTablePrimaryKeyColumns,
                        out var oldTablePrimaryKeyColumns);
                    var updatedRows = LoadUpdatedRows(mergedTable, dataSetContainingMerge, r);
                    var r2 = new DataRelation("CatchDeleted", oldTablePrimaryKeyColumns, actualTablePrimaryKeyColumns,
                        false);
                    dataSetContainingMerge.Relations.Add(r2);
                    var deletedRows = updatedRows;
                    deletedRows = LoadDeletedRows(oldTable, mergedTable, updatedRows, r2, deletedRows);
                    var r3 = new DataRelation("CatchInserted", actualTablePrimaryKeyColumns, oldTablePrimaryKeyColumns,
                        false);
                    dataSetContainingMerge.Relations.Add(r3);
                    var insertedRows = deletedRows;
                    modifiedRows = LoadInsertedRows(actualTable, oldTable, mergedTable, r3, insertedRows);
                }

                return mergedTable;
            }
        }

        modifiedRows = 0;
        return null;
    }

    private void CreateMergeTable(DataTable? actualTable, DataTable? mergedTable,
        DataSet dataSetContainingMerge, DataRelation r)
    {
        dataSetContainingMerge.Relations.Add(r);
        for (var i = 0; i < actualTable?.Columns.Count; i++)
        {
            mergedTable?.Columns.Add(actualTable.Columns[i].ColumnName, actualTable.Columns[i].DataType);
        }
    }

    private void InitializeColumnsForFirstRelationship(DataTable? actualTable, DataTable? oldTable,
        DataSet ds,
        out DataColumn[] actualtablecolumns,
        out DataColumn[] oldtablecolumns)
    {
        actualtablecolumns = new DataColumn[ds.Tables[0].Columns.Count];
        for (var i = 0; i < actualtablecolumns.Length; i++)
        {
            if (actualTable != null)
            {
                actualtablecolumns[i] = actualTable.Columns[i];
            }
        }

        oldtablecolumns = new DataColumn[ds.Tables[1].Columns.Count];
        for (var i = 0; i < oldtablecolumns.Length; i++)
        {
            if (oldTable != null)
            {
                oldtablecolumns[i] = oldTable.Columns[i];
            }
        }
    }

    private void InitializeColumsForRelationship(DataTable? actualTable, DataTable? oldTable,
        string[] primaryKeys,
        out DataColumn[] actualTablePrimaryKeyColumns,
        out DataColumn[] oldTablePrimaryKeyColumns)
    {
        actualTablePrimaryKeyColumns = new DataColumn[primaryKeys.Length];
        for (var i = 0; i < actualTablePrimaryKeyColumns.Length; i++)
        {
            if (actualTable != null)
            {
                actualTablePrimaryKeyColumns[i] = actualTable.Columns[primaryKeys[i]];
            }
        }

        oldTablePrimaryKeyColumns = new DataColumn[primaryKeys.Length];
        for (var i = 0; i < oldTablePrimaryKeyColumns.Length; i++)
        {
            if (oldTable != null)
            {
                oldTablePrimaryKeyColumns[i] = oldTable.Columns[primaryKeys[i]];
            }
        }
    }

    private int LoadDeletedRows(DataTable? oldTable, DataTable? mergedTable, int updatedRows, DataRelation r2,
        int deletedRows)
    {
        mergedTable?.BeginLoadData();
        for (var i = 0; i < oldTable?.Rows.Count; i++)
        {
            DataRow[]? childrows;
            var parentrow = oldTable.Rows[i];
            try
            {
                childrows = parentrow.GetChildRows(r2);
            }
            catch (Exception)
            {
                childrows = null;
            }

            if (childrows == null || childrows.Length == 0)
            {
                deletedRows++;
                mergedTable?.LoadDataRow(oldTable.Rows[i].ItemArray, true);
            }
        }

        mergedTable?.EndLoadData();
        for (var i = updatedRows + 1; i < deletedRows; i++)
        {
            if (mergedTable != null)
            {
                mergedTable.Rows[i].BeginEdit();
                mergedTable.Rows[i].Delete();
                mergedTable.Rows[i].EndEdit();
            }
        }

        return deletedRows;
    }

    private int LoadInsertedRows(DataTable? actualTable, DataTable? oldTable, DataTable? mergedTable,
        DataRelation r3, int insertedRows)
    {
        mergedTable?.BeginLoadData();
        for (var i = 0; i < oldTable?.Rows.Count; i++)
        {
            DataRow[]? childrows = null;
            var parentrow = actualTable?.Rows[i];
            try
            {
                if (parentrow != null)
                {
                    childrows = parentrow.GetChildRows(r3);
                }
            }
            catch (Exception)
            {
                childrows = null;
            }

            if (childrows == null || childrows.Length == 0)
            {
                insertedRows++;
                if (actualTable != null)
                {
                    mergedTable?.LoadDataRow(actualTable.Rows[i].ItemArray, true);
                }
            }
        }

        mergedTable?.EndLoadData();
        return insertedRows;
    }

    private int LoadUpdatedRows(DataTable? mergedTable, DataSet ds, DataRelation r)
    {
        var updatedRows = 0;
        if (mergedTable != null)
        {
            mergedTable.BeginLoadData();
            for (var i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                var parentrow = ds.Tables[0].Rows[i];
                var childrows = parentrow.GetChildRows(r);
                if (childrows.Length == 0)
                {
                    updatedRows++;
                    mergedTable.LoadDataRow(parentrow.ItemArray, true);
                }
            }

            mergedTable.EndLoadData();
            for (var i = 0; i < updatedRows; i++)
            {
                mergedTable.Rows[i].BeginEdit();
                for (var j = 0; j < mergedTable.Columns.Count; j++)
                {
                    mergedTable.Rows[i][j] = mergedTable.Rows[i].ItemArray[j];
                }

                mergedTable.Rows[i].EndEdit();
            }
        }

        return updatedRows;
    }
}