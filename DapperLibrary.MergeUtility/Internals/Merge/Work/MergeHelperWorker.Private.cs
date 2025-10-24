#if NET461
extern alias ms;
using DataColumn = ms::System.Data.DataColumn;
using DataRow = ms::System.Data.DataRow;
using DataTable = ms::System.Data.DataTable;
#else
using DataColumn = System.Data.DataColumn;
using DataRow = System.Data.DataRow;
using DataTable = System.Data.DataTable;
#endif
using System;
using System.Collections.Generic;
using System.Linq;
using DapperLibrary.Base;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions;
using DapperLibrary.Interfaces.Data;
using DapperLibrary.Model;

namespace DapperLibrary.Merge.Work;

internal partial class MergeHelperWorker : ICommandsContainer
{
    private static DataTable? GetOriginalTableRow(IDapperContext database, string? tableName, int rowIndex,
        string[]? primaryKeys, string[]? fieldNames, Type[]? fieldTypes,
        KeyValuePair<string, object>[]? otherFieldValues,
        CollectionWrapper<DataRow>? sourceDataTableRows, ref string? selectSql)
    {
        database.GetPrimaryKeyParameters(rowIndex, primaryKeys,
            otherFieldValues, sourceDataTableRows?.EnsureList().ToArray()?? new DataRow[0], out var parameters);
        if (string.IsNullOrEmpty(selectSql))
        {
            selectSql =
                $@"SELECT * FROM {database.EncloseInIdentifiers(tableName)} WHERE 
                                    {database.MakePrimaryKeysWhere(primaryKeys, parameters)}";
        }

        database
            .ArrangeParameters(parameters, fieldNames, fieldTypes, out var parameterValues);

        if (parameterValues != null)
        {
            return database.GetDataTable(selectSql, parameterValues);
        }

        return null;
    }

    private void InitializeMerge(ref string[]? primaryKeys, out DataTable? sourceDataTable,
        out CollectionWrapper<DataRow>? sourceDataTableRows,
        out CollectionWrapperByName<DataColumn>? sourceDataTableColumns, out int savedRows,
        out string[]? fieldNames, out Type[]? fieldTypes, out Dictionary<string, bool>? allowDbNulls,
        out string[]? columnNames)
    {
        if (_mergeHelper.Offset < 0)
        {
            _mergeHelper.Offset = 0;
        }

        sourceDataTable = _mergeHelper.TableNameWrapper.DataTable;
        sourceDataTableRows = CollectionWrapper<DataRow>.Create(sourceDataTable?.Rows);
        sourceDataTableColumns = CollectionWrapperByName<DataColumn>.Create(sourceDataTable?.Columns,
            s => (s as DataColumn)?.ColumnName??string.Empty, s => (DataColumn)s);

        savedRows = 0;
        bool[] allowNulls;
        string[] primaryKeysFields= _mergeHelper.Database.GetPrimaryKeyColumnNames(_mergeHelper.TableName).ToArray();
        fieldNames = _mergeHelper.Database.GetColumnNames(_mergeHelper.TableName).ToArray();
        fieldTypes = (_mergeHelper.Database).GetColumnTypes(_mergeHelper.TableName).ToArray();
        allowNulls = (_mergeHelper.Database).GetAllowDbNulls(_mergeHelper.TableName).ToArray();
        primaryKeys ??= primaryKeysFields;
        allowDbNulls = DictionaryHelper.ToDictionary(allowNulls, fieldNames);
        columnNames = sourceDataTableColumns?.EnsureList().Select(c => c.ColumnName).ToArray();
    }
}