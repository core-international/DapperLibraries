#if NET461
extern alias ms;
using DbParameter = ms::System.Data.Common.DbParameter;
using DataRow = ms::System.Data.DataRow;
#else
using DbParameter = System.Data.Common.DbParameter;
using DataRow = System.Data.DataRow;
#endif
using System;
using System.Collections.Generic;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions;
using DapperLibrary.Merge.Statements.Base;
using DapperLibrary.StatementBuilder;

namespace DapperLibrary.Merge.Statements;

internal class RowInsertHelper : RowHelperBase
{
    public RowInsertHelper(MergeHelperInternal mergeHelper) : base(mergeHelper)
    {
    }

    public string? Where { get; set; }

    public override void InvokeRowModified(DataRow dataRow, int rowIndex)
    {
        MergeHelper.InvokeRowInserted(MergeHelper,
            new ValueEventArgs<Tuple<DataRow, int>>(new Tuple<DataRow, int>(dataRow, rowIndex)));
    }

    protected override DbParameter[]? InitializeCommandText(IDapperContext database, DataRow rowWithNewValues,
        DataRow? rowWithOriginalValues,
        string[]? columnsUsedInWhere,
        KeyValuePair<string, object>[]? otherFieldValues,
        int counterIndex, ref int offset, ref string? commandText,
        ref string[]? primaryKeys,
        out KeyValuePair<string, object>[]? columnValues, out object?[]? parameterValues)
    {
        DbParameter[]? parameters;
        var context = ((DapperContext)MergeHelper.Database);
        if (commandText == null)
        {
            commandText = MergeCommandBuilder.MakeInsertStatementFromDataRow(rowWithNewValues,
                MergeHelper.TableName, ref offset, out parameters, counterIndex, 
                otherFieldValues, Where);
            columnValues = parameters.CreateColumnValues();
        }
        else
        {
            parameters = new ParameterBuilder(context).MakeInsertParameters(counterIndex,
                rowWithNewValues, out columnValues, otherFieldValues);
            offset += parameters.Length;
        }


        var dapperSchema = context.DapperSchema;
        var fieldNames = dapperSchema.GetColumnNames(MergeHelper.TableName).ToArray();
        var fieldTypes = dapperSchema.GetColumnTypes(MergeHelper.TableName);
        var keys = dapperSchema.GetPrimaryKeyColumnNames(MergeHelper.TableName).ToArray();
        if (primaryKeys == null)
        {
            primaryKeys = keys;
        }

        database.ArrangeParameters(parameters, fieldNames, fieldTypes, out parameterValues);
        return parameters;
    }
}