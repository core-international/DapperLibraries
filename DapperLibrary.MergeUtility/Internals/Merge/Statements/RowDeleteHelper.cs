using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using CoreLibrary.Model.EventArgs;
using DapperLibrary.DataAccess.StatementBuilder;
using DapperLibrary.DbContexts;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Internals.Merge.Statements.Base;

namespace DapperLibrary.Internals.Merge.Statements;

internal class RowDeleteHelper : RowHelperBase
{
    public RowDeleteHelper(MergeHelperInternal mergeHelper) : base(mergeHelper)
    {
    }

    public override void InvokeRowModified(DataRow dataRow, int rowIndex)
    {
        MergeHelper.InvokeRowDeleted(MergeHelper,
            new ValueEventArgs<Tuple<DataRow, int>>(new Tuple<DataRow, int>(dataRow, rowIndex)));
    }

    protected override DbParameter[] InitializeCommandText(DapperContext database, DataRow rowWithNewValues,
        DataRow rowWithOriginalValues, string[] columnsUsedInWhere, KeyValuePair<string, object>[] otherFieldValues,
        int counterIndex, ref int offset, ref string commandText, ref string[] primaryKeys,
        out KeyValuePair<string, object>[] columnValues, out object[] parameterValues)
    {
        DbParameter[] parameters;
        columnValues = null;
        if (commandText == null)
        {
            commandText = MergeCommandBuilder.MakeDeleteStatementFromDataRow(rowWithOriginalValues,
                MergeHelper.TableName,
                columnsUsedInWhere, out parameters, ref offset);
        }
        else
        {
            parameters =
                new ParameterBuilder(database).MakeDeleteParameters(rowWithOriginalValues, columnsUsedInWhere);
        }

        parameterValues = MergeHelper.Database.ToParameterValues(parameters);
        return parameters;
    }
}