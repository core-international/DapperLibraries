#if NET461
extern alias ms;

using DataColumn = ms::System.Data.DataColumn;
using DataRow = ms::System.Data.DataRow;
using DataTable = ms::System.Data.DataTable;
using DbParameter = ms::System.Data.Common.DbParameter;
#else
using System.Data;
using System.Data.Common;
#endif
using System;
using System.Collections.Generic;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions;
using DapperLibrary.Merge.Statements.Base;
using DapperLibrary.StatementBuilder;

namespace DapperLibrary.Merge.Statements;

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

    protected override DbParameter[]? InitializeCommandText(IDapperContext database, DataRow rowWithNewValues,
        DataRow? rowWithOriginalValues, string[]? columnsUsedInWhere, KeyValuePair<string, object>[]? otherFieldValues,
        int counterIndex, ref int offset, ref string? commandText, ref string[]? primaryKeys,
        out KeyValuePair<string, object>[]? columnValues, out object?[]? parameterValues)
    {
        DbParameter[]? parameters;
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