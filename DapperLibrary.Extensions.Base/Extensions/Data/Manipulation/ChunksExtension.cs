using System.Collections.Generic;
using System.Linq;
using DapperLibrary;

#pragma warning disable IDE0130
namespace System.Data;
#pragma warning restore IDE0130

public static class ChunksExtension
{
    extension(DataTable? dataTable)
    {
        public List<DataTable?> ToChunks(int batchSize)
        {
            return ToChunks(dataTable, batchSize, true);
        }

        public List<DataTable?> ToChunks(int batchSize, bool setProgressiveName)
        {
            var tables = new List<DataTable?>();
            var originalRowIndex = 0;
            var chunkNumber = 1;
            HandleChunks(dataTable?.Rows, tables, batchSize, setProgressiveName, ref originalRowIndex, ref chunkNumber);

            return tables;
        }
    }

    private static void HandleChunks(DataRowCollection? rows, List<DataTable?> tables, int batchSize, bool setProgressiveName,
        ref int originalRowIndex, ref int chunkNumber)
    {
        var originalTable = rows?.Cast<DataRow>().FirstOrDefault()?.Table;
        if (originalTable == null)
        {
            return;
        }
        var newDt = originalTable.Clone();
        SetTableName(originalTable, setProgressiveName, newDt, chunkNumber);
        newDt.Clear();
        if (rows != null)
        {
            foreach (DataRow row in rows)
            {
                var newRow = newDt.NewRow();

                object[] objects;
                var detached = false;
                switch (row.RowState)
                {
                    case DataRowState.Unchanged:
                        newRow.ItemArray = row.ItemArray;
                        newDt.Rows.Add(newRow);
                        newRow.AcceptChanges();
                        break;
                    case DataRowState.Added:
                        newRow.ItemArray = row.ItemArray;
                        newDt.Rows.Add(newRow);
                        newRow.AcceptChanges();
                        newRow.SetAdded();
                        break;
                    case DataRowState.Modified:
                        objects = row.GetOriginalItemArray();

                        newRow.ItemArray = objects;
                        newDt.Rows.Add(newRow);
                        newRow.AcceptChanges();
                        SetNewValues(objects, originalTable, newRow, row);
                        break;
                    case DataRowState.Deleted:
                        objects = row.GetOriginalItemArray();

                        newRow.ItemArray = objects;
                        newDt.Rows.Add(newRow);
                        newRow.AcceptChanges();
                        newRow.Delete();
                        break;
                    case DataRowState.Detached:
                        detached = true;
                        break;
                }

                if (detached)
                {
                    continue;
                }

                originalRowIndex++;
                if (originalRowIndex == batchSize)
                {
                    tables.Add(newDt);
                    chunkNumber++;
                    newDt = originalTable.Clone();
                    SetTableName(originalTable, setProgressiveName, newDt, chunkNumber);
                    newDt.Clear();
                    originalRowIndex = 0;
                }
            }
        }

        if (newDt.Rows.Count > 0 || (newDt.GetChanges(DataRowState.Deleted)?.Rows.Count ?? 0) > 0)
        {
            tables.Add(newDt);
            chunkNumber++;
            newDt = originalTable.Clone();
            SetTableName(originalTable, setProgressiveName, newDt, chunkNumber);
            newDt.Clear();
        }
    }

    private static void SetNewValues(object[] objects, DataTable originalTable, DataRow newRow, DataRow row)
    {
        for (var index = 0; index < objects.Length; index++)
        {
            if (originalTable.Columns[index].ReadOnly)
            {
                continue;
            }

            newRow[index] = row[index, DataRowVersion.Current];
        }
    }

    private static void SetTableName(DataTable originalTable, bool setProgressiveName, DataTable newDt, 
        int chunkNumber)
    {
        if (setProgressiveName)
        {
            newDt.TableName = $"{originalTable.TableName}_" + chunkNumber;
        }
        else
        {
            newDt.TableName = originalTable.TableName;
        }
    }

}