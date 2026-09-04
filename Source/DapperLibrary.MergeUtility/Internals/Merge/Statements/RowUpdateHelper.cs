#if NET461
extern alias ms;
using DbParameter = ms::System.Data.Common.DbParameter;
using DataColumn = ms::System.Data.DataColumn;
using DataRow = ms::System.Data.DataRow;
using DataTable = ms::System.Data.DataTable;
#else
using DbParameter = System.Data.Common.DbParameter;
using DataColumn = System.Data.DataColumn;
using DataRow = System.Data.DataRow;
using DataTable = System.Data.DataTable;
#endif
using System;
using System.Collections.Generic;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions;
using DapperLibrary.Merge.Statements.Base;
using DapperLibrary.Model;
using DapperLibrary.StatementBuilder;

namespace DapperLibrary.Merge.Statements;

internal class RowUpdateHelper : RowHelperBase
{
    public RowUpdateHelper(MergeHelperInternal mergeHelper) : base(mergeHelper)
    {
    }

    public override void InvokeRowModified(DataRow dataRow, int rowIndex)
    {
        MergeHelper.InvokeRowUpdated(MergeHelper,
            new ValueEventArgs<Tuple<DataRow, int>>(new Tuple<DataRow, int>(dataRow, rowIndex)));
    }

    public override bool ToUpdate(CollectionByName<DataColumn>? sourceDataTableColumns,
        DataTable? originalTableRow,
        CollectionWrapper<DataRow>? sourceDataTableRows, int index, Dictionary<string, bool>? allowDbNulls)
    {
        return sourceDataTableColumns.CompareRows(originalTableRow,
            sourceDataTableRows, index, allowDbNulls);
    }

    protected override DbParameter[]? InitializeCommandText(IDapperContext database, DataRow rowWithNewValues,
        DataRow? rowWithOriginalValues, string[]? columnsUsedInWhere,
        KeyValuePair<string, object>[]? otherFieldValues,
        int counterIndex, ref int offset, ref string? commandText, ref string[]? primaryKeys,
        out KeyValuePair<string, object>[]? columnValues, out object?[]? parameterValues)
    {
        DbParameter[]? parameters;
        if (commandText == null)
        {
            var oldOffset = offset;
            commandText = MergeCommandBuilder.MakeUpdateStatementFromDataRow(rowWithNewValues,
                rowWithOriginalValues, MergeHelper.TableName, columnsUsedInWhere, ref oldOffset, 
                out parameters);
        }
        else
        {
            parameters = new ParameterBuilder(MergeHelper.Database).MakeUpdateParameters(rowWithNewValues,
                rowWithOriginalValues, columnsUsedInWhere);
        }

        columnValues = parameters.CreateColumnValues();
        parameterValues = MergeHelper.Database.ToParameterValues(parameters);
        return parameters;
    }
}