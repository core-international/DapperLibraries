using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Internals.Base;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Internals.Interfaces.Data;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Merge.Work;

internal partial class MergeHelperWorker : ICommandsContainer
{
    private static DataTable GetOriginalTableRow(DapperContext database, string tableName, int rowIndex,
        string[] primaryKeys, string[] fieldNames, Type[] fieldTypes,
        KeyValuePair<string, object>[] otherFieldValues,
        CollectionWrapper<DataRow> sourceDataTableRows, ref string selectSql)
    {
        database.GetPrimaryKeyParameters(rowIndex, primaryKeys,
            otherFieldValues, sourceDataTableRows.EnsureList().ToArray(), out var parameters);
        if (string.IsNullOrEmpty(selectSql))
        {
            selectSql =
                $@"SELECT * FROM {database.EncloseInIdentifiers(tableName)} WHERE 
                                    {database.MakePrimaryKeysWhere(primaryKeys, parameters)}";
        }

        database
            .ArrangeParameters(parameters, fieldNames, fieldTypes, out var parameterValues);

        return database.GetDataTable(selectSql, parameterValues);
    }

    private void InitializeMerge(ref string[] primaryKeys, out DataTable sourceDataTable,
        out CollectionWrapper<DataRow> sourceDataTableRows,
        out CollectionWrapperByName<DataColumn> sourceDataTableColumns, out int savedRows,
        out string[] fieldNames, out Type[] fieldTypes, out Dictionary<string, bool> allowDbNulls,
        out string[] columnNames)
    {
        if (_mergeHelper.Offset < 0)
        {
            _mergeHelper.Offset = 0;
        }

        sourceDataTable = _mergeHelper.TableNameWrapper.DataTable;
        sourceDataTableRows = CollectionWrapper<DataRow>.Create(sourceDataTable.Rows);
        sourceDataTableColumns = CollectionWrapperByName<DataColumn>.Create(sourceDataTable.Columns,
            s => (s as DataColumn)?.ColumnName, s => s as DataColumn);

        savedRows = 0;
        bool[] allowNulls;
        string[] primaryKeysFields= ((DapperContext)_mergeHelper.Database).GetPrimaryKeyColumnNames(_mergeHelper.TableName).ToArray();
        fieldNames = ((DapperContext)_mergeHelper.Database).GetColumnNames(_mergeHelper.TableName).ToArray();
        fieldTypes = ((DapperContext)_mergeHelper.Database).GetColumnTypes(_mergeHelper.TableName).ToArray();
        allowNulls = ((DapperContext)_mergeHelper.Database).GetAllowDbNulls(_mergeHelper.TableName).ToArray();
        primaryKeys = primaryKeys ?? primaryKeysFields;
        allowDbNulls = DictionaryHelper.ToDictionary(allowNulls, fieldNames);
        columnNames = sourceDataTableColumns.EnsureList().Select(c => c.ColumnName).ToArray();
    }
}