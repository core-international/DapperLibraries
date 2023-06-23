using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using PropertyBagLibrary.Delegates;

namespace PropertyBagLibrary.Extensions;

public static class PrimaryKeyPatchRestore
{
    public static Task<Dictionary<string, string?[]>> PutGeneratedPrimaryKeyAsync(this DapperContext dapperContext, DataSet dataSet,
        IList<(string, string)> valueTuples, string generatedIdName, string historicalIdName,
        ProcessColumnDelegate processColumn)
    {
        return PatchPrimaryKeyAsync(dapperContext, dataSet, generatedIdName, historicalIdName, valueTuples, processColumn);
    }

    public static Task<string?[]> PutGeneratedPrimaryKeyAsync(this DapperContext dapperContext, DataTable dataTable,
        IList<(string, string)> valueTuples,
        string generatedIdName, string historicalIdName,
        ProcessColumnDelegate processColumn)
    {
        return PatchPrimaryKeyAsync(dapperContext, dataTable, generatedIdName, historicalIdName, valueTuples, processColumn);
    }

    public static Task<Dictionary<string, string?[]>> PutHistoricalPrimaryKeyAsync(this DapperContext dapperContext, DataSet dataSet,
        IList<(string, string)> valueTuples,
        string historicalIdName, string generatedIdName,
        ProcessColumnDelegate processColumn)
    {
        return PatchPrimaryKeyAsync(dapperContext, dataSet, historicalIdName, generatedIdName, valueTuples, processColumn);
    }


    private static async Task<Dictionary<string, string?[]>> PatchPrimaryKeyAsync(DapperContext dapperContext, DataSet dataSet, string columnToFind,
        string columnToPut, IList<(string, string)> valueTuples, ProcessColumnDelegate processColumn)
    {
        var oldPrimaryKeys = new Dictionary<string, string?[]>();
        for (var i = 0; i < dataSet.Tables.Count; i++)
        {
            var dataTable = dataSet.Tables[i];
            var oldPrimaryKey=await PatchPrimaryKeyAsync(dapperContext, dataTable, columnToFind, columnToPut, valueTuples, processColumn);
            oldPrimaryKeys.Add(dataTable.TableName, oldPrimaryKey);
        }

        return oldPrimaryKeys;
    }

    private static async Task<string?[]> PatchPrimaryKeyAsync(DapperContext dapperContext, DataTable dataTable, string columnToFind,
        string columnToPut, IList<(string, string)> valueTuples, ProcessColumnDelegate processColumn)
    {
        var oldPrimaryKeys = new string?[dataTable.Rows.Count];
        var columns = dataTable.Columns;
        if (dataTable.Rows.Count == 0)
        {
#if NET35 || NET40 || NET45
            return new string?[0];
#else
            return Array.Empty<string>();
#endif
        }

        for (var index = 0; index < dataTable.Rows.Count; index++)
        {
            var row = dataTable.Rows[index];
            foreach (DataColumn dataColumn in columns)
            {
                foreach (var valueTuple in valueTuples)
                {
                    (var result, oldPrimaryKeys[index])=await processColumn.Invoke(dapperContext, dataColumn, row, valueTuple.Item1,
                        valueTuple.Item2, columnToFind, columnToPut);
                    if (result)
                    {
                        break;
                    }
                }
            }
        }

        return oldPrimaryKeys;
    }
}