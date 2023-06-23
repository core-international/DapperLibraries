using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using CoreLibrary.Model.EventArgs;
using DapperLibrary.DataAccess.StatementBuilder;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Internals.Merge.Statements.Base;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Merge.Statements;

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

    public override bool ToUpdate(CollectionWrapperByName<DataColumn> sourceDataTableColumns,
        DataTable originalTableRow,
        CollectionWrapper<DataRow> sourceDataTableRows, int index, Dictionary<string, bool> allowDbNulls)
    {
        return sourceDataTableColumns.CompareRows(originalTableRow,
            sourceDataTableRows, index, allowDbNulls);
    }

    protected override DbParameter[] InitializeCommandText(DapperContext database, DataRow rowWithNewValues,
        DataRow rowWithOriginalValues, string[] columnsUsedInWhere,
        KeyValuePair<string, object>[] otherFieldValues,
        int counterIndex, ref int offset, ref string commandText, ref string[] primaryKeys,
        out KeyValuePair<string, object>[] columnValues, out object[] parameterValues)
    {
        DbParameter[] parameters;
        if (commandText == null)
        {
            var oldOffset = offset;
            commandText = MergeCommandBuilder.MakeUpdateStatementFromDataRow(rowWithNewValues,
                rowWithOriginalValues, MergeHelper.TableName, columnsUsedInWhere, ref oldOffset, out parameters);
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