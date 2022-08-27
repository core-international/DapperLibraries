using System;
using System.Collections.Generic;
using System.Data;
using DapperLibrary.DbContexts;
using PropertyBagLibrary.Delegates;

namespace PropertyBagLibrary.Extensions;

/// <summary>
///     PrimaryKeyPatchRestore class.
/// </summary>
public static class PrimaryKeyPatchRestore
{
    /// <summary>
    ///     Puts the generated primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="valueTuples">The value tuples.</param>
    /// <param name="generatedIdName">Name of the generated identifier.</param>
    /// <param name="historicalIdName">Name of the historical identifier.</param>
    /// <param name="processColumn">The process column.</param>
    public static void PutGeneratedPrimaryKey(this DapperContext dapperContext, DataSet dataSet,
        IList<(string, string)> valueTuples, string generatedIdName, string historicalIdName,
        ProcessColumnDelegate processColumn)
    {
        PatchPrimaryKey(dapperContext, dataSet, generatedIdName, historicalIdName, valueTuples, processColumn,
            out _);
    }

    /// <summary>
    ///     Puts the generated primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="valueTuples">The value tuples.</param>
    /// <param name="oldPrimaryKeys">The old primary keys.</param>
    /// <param name="generatedIdName">Name of the generated identifier.</param>
    /// <param name="historicalIdName">Name of the historical identifier.</param>
    /// <param name="processColumn">The process column.</param>
    public static void PutGeneratedPrimaryKey(this DapperContext dapperContext, DataSet dataSet,
        IList<(string, string)> valueTuples,
        out Dictionary<string, string[]> oldPrimaryKeys, string generatedIdName, string historicalIdName,
        ProcessColumnDelegate processColumn)
    {
        PatchPrimaryKey(dapperContext, dataSet, generatedIdName, historicalIdName, valueTuples, processColumn,
            out oldPrimaryKeys);
    }

    /// <summary>
    ///     Puts the generated primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="valueTuples">The value tuples.</param>
    /// <param name="generatedIdName">Name of the generated identifier.</param>
    /// <param name="historicalIdName">Name of the historical identifier.</param>
    /// <param name="processColumn">The process column.</param>
    public static void PutGeneratedPrimaryKey(this DapperContext dapperContext, DataTable dataTable,
        IList<(string, string)> valueTuples, string generatedIdName, string historicalIdName,
        ProcessColumnDelegate processColumn)
    {
        PatchPrimaryKey(dapperContext, dataTable, generatedIdName, historicalIdName, valueTuples, processColumn,
            out _);
    }

    /// <summary>
    ///     Puts the generated primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="valueTuples">The value tuples.</param>
    /// <param name="oldPrimaryKeys">The old primary keys.</param>
    /// <param name="generatedIdName">Name of the generated identifier.</param>
    /// <param name="historicalIdName">Name of the historical identifier.</param>
    /// <param name="processColumn">The process column.</param>
    public static void PutGeneratedPrimaryKey(this DapperContext dapperContext, DataTable dataTable,
        IList<(string, string)> valueTuples,
        out string[] oldPrimaryKeys, string generatedIdName, string historicalIdName,
        ProcessColumnDelegate processColumn)
    {
        PatchPrimaryKey(dapperContext, dataTable, generatedIdName, historicalIdName, valueTuples, processColumn,
            out oldPrimaryKeys);
    }

    /// <summary>
    ///     Puts the historical primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="valueTuples">The value tuples.</param>
    /// <param name="historicalIdName">Name of the historical identifier.</param>
    /// <param name="generatedIdName">Name of the generated identifier.</param>
    /// <param name="processColumn">The process column.</param>
    public static void PutHistoricalPrimaryKey(this DapperContext dapperContext, DataSet dataSet,
        IList<(string, string)> valueTuples, string historicalIdName, string generatedIdName,
        ProcessColumnDelegate processColumn)
    {
        PatchPrimaryKey(dapperContext, dataSet, historicalIdName, generatedIdName, valueTuples, processColumn,
            out _);
    }

    /// <summary>
    ///     Puts the historical primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="valueTuples">The value tuples.</param>
    /// <param name="oldPrimaryKeys">The old primary keys.</param>
    /// <param name="historicalIdName">Name of the historical identifier.</param>
    /// <param name="generatedIdName">Name of the generated identifier.</param>
    /// <param name="processColumn">The process column.</param>
    public static void PutHistoricalPrimaryKey(this DapperContext dapperContext, DataSet dataSet,
        IList<(string, string)> valueTuples,
        out Dictionary<string, string[]> oldPrimaryKeys, string historicalIdName, string generatedIdName,
        ProcessColumnDelegate processColumn)
    {
        PatchPrimaryKey(dapperContext, dataSet, historicalIdName, generatedIdName, valueTuples, processColumn,
            out oldPrimaryKeys);
    }

    /// <summary>
    ///     Puts the historical primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="valueTuples">The value tuples.</param>
    /// <param name="historicalIdName">Name of the historical identifier.</param>
    /// <param name="generatedIdName">Name of the generated identifier.</param>
    /// <param name="processColumn">The process column.</param>
    public static void PutHistoricalPrimaryKey(this DapperContext dapperContext, DataTable dataTable,
        IList<(string, string)> valueTuples, string historicalIdName, string generatedIdName,
        ProcessColumnDelegate processColumn)
    {
        PatchPrimaryKey(dapperContext, dataTable, historicalIdName, generatedIdName, valueTuples, processColumn,
            out _);
    }

    /// <summary>
    ///     Puts the historical primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="valueTuples">The value tuples.</param>
    /// <param name="oldPrimaryKeys">The old primary keys.</param>
    /// <param name="historicalIdName">Name of the historical identifier.</param>
    /// <param name="generatedIdName">Name of the generated identifier.</param>
    /// <param name="processColumn">The process column.</param>
    public static void PutHistoricalPrimaryKey(this DapperContext dapperContext, DataTable dataTable,
        IList<(string, string)> valueTuples,
        out string[] oldPrimaryKeys, string historicalIdName, string generatedIdName,
        ProcessColumnDelegate processColumn)
    {
        PatchPrimaryKey(dapperContext, dataTable, historicalIdName, generatedIdName, valueTuples, processColumn,
            out oldPrimaryKeys);
    }

    /// <summary>
    ///     Patches the primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="columnToFind">The column to find.</param>
    /// <param name="columnToPut">The column to put.</param>
    /// <param name="valueTuples">The value tuples.</param>
    /// <param name="processColumn">The process column.</param>
    /// <param name="oldPrimaryKeys">The old primary keys.</param>
    private static void PatchPrimaryKey(DapperContext dapperContext, DataSet dataSet, string columnToFind,
        string columnToPut, IList<(string, string)> valueTuples, ProcessColumnDelegate processColumn,
        out Dictionary<string, string[]> oldPrimaryKeys)
    {
        oldPrimaryKeys = new Dictionary<string, string[]>();
        for (var i = 0; i < dataSet.Tables.Count; i++)
        {
            var dataTable = dataSet.Tables[i];
            PatchPrimaryKey(dapperContext, dataTable, columnToFind, columnToPut, valueTuples, processColumn,
                out var oldPrimaryKey);
            oldPrimaryKeys.Add(dataTable.TableName, oldPrimaryKey);
        }
    }

    /// <summary>
    ///     Patches the primary key.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="columnToFind">The column to find.</param>
    /// <param name="columnToPut">The column to put.</param>
    /// <param name="valueTuples">The value tuples.</param>
    /// <param name="processColumn">The process column.</param>
    /// <param name="oldPrimaryKeys">The old primary keys.</param>
    private static void PatchPrimaryKey(DapperContext dapperContext, DataTable dataTable, string columnToFind,
        string columnToPut, IList<(string, string)> valueTuples, ProcessColumnDelegate processColumn,
        out string[] oldPrimaryKeys)
    {
        oldPrimaryKeys = new string[dataTable.Rows.Count];
        var columns = dataTable.Columns;
        if (dataTable.Rows.Count == 0)
        {
            oldPrimaryKeys = Array.Empty<string>();
            return;
        }

        for (var index = 0; index < dataTable.Rows.Count; index++)
        {
            var row = dataTable.Rows[index];
            foreach (DataColumn dataColumn in columns)
            {
                foreach (var valueTuple in valueTuples)
                {
                    if (processColumn(dapperContext, dataColumn, row,
                            valueTuple.Item1!,
                            valueTuple.Item2!, columnToFind, columnToPut, out oldPrimaryKeys[index]))
                    {
                        break;
                    }
                }
            }
        }
    }
}