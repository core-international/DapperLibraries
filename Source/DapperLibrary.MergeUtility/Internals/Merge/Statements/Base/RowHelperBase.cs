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
using System.Linq;
using DapperLibrary.Data.Helpers;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions;
using DapperLibrary.Model;
using DapperLibrary.StatementBuilder;
using ILogger = Microsoft.Extensions.Logging.ILogger;
using System.Diagnostics;
using DapperLibrary.Factory;

namespace DapperLibrary.Merge.Statements.Base;

internal abstract class RowHelperBase
{
    protected ILogger? Logger;

    protected MergeHelperInternal MergeHelper;

    protected RowHelperBase(MergeHelperInternal mergeHelper)
    {
        MergeHelper = mergeHelper;
        Logger = ((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger();
        MergeCommandBuilder = new MergeCommandBuilder(MergeHelper.Database);
    }

    protected MergeCommandBuilder MergeCommandBuilder { get; }

    public abstract void InvokeRowModified(DataRow dataRow, int rowIndex);

    public int ProcessFromDataRow(DataRow rowWithNewValues, DataRow? rowWithOriginalValues,
        int rowIndex,
        ProcessDataRowBeforeSave? processRowBeforeSave, KeyValuePair<string, object>[]? otherFieldValues,
        ref string[]? primaryKeys, ref string[]? columnsUsedInWhere, ref int offset, ref string? commandText,
        DmlCommandType commandType, out KeyValuePair<string, object>[]? columnValues)
    {
        var isSaved = 0;
        var b = commandText == null;
        if (b && MergeHelper.UseParameters)
        {
            offset = MergeHelper.Values.Count;
        }

        var parameters = InitializeCommandText(MergeHelper.Database, rowWithNewValues, 
            rowWithOriginalValues, columnsUsedInWhere, otherFieldValues, 
            ((DapperContext)MergeHelper.Database).DapperSchema.GetIdentityColumnIndex(MergeHelper.TableName), ref offset, 
            ref commandText, ref primaryKeys, out columnValues, out _);

        string? oldText = null;
        if (!b)
        {
            oldText = commandText;
        }

        if (!InvokeProcessRowBeforeSave(rowWithNewValues, rowIndex, primaryKeys, ref offset, 
                processRowBeforeSave, commandType, parameters))
        {
            if (MergeHelper.ExecuteSqlImmediately)
            {
                MergeHelper.Database.ValidateFields(parameters, MergeHelper.TableName);
                var parameterValues =
                    MergeHelper.Database.ArrangeParameters(parameters, MergeHelper.TableName,
                        out columnsUsedInWhere);
                var text = commandText ?? string.Empty;
                if (MergeHelper.UseParameters && b)
                {
                    text = ParameterReplacerHelper.ReplaceToNoOffsetParameters(text, MergeHelper.Values.Count);
                }

                if (!MergeHelper.UseParameters)
                {
                    var arrangeParameters = MergeHelper.Database.ArrangeParameters(parameters, 
                        MergeHelper.TableName, out _) ?? new object[0];
                    text = string.Format(text ?? String.Empty, arrangeParameters.Select(p => 
                        GetParameterValeAsString(p ?? string.Empty, MergeHelper.Database)).ToArray());
                    parameterValues = new object[0];
                }
                isSaved = MergeHelper.Database.Operations.SetData(text, parameterValues ?? new object[0]);
                if (MergeHelper.UseParameters && !b)
                {
                    var array = GetArray(parameters);
                    text = string.Format(commandText ?? string.Empty, array);
                    MergeHelper.AddStatement(text, MergeHelper.UseParameters ? parameters : null);
                }
                else
                {
                    var updateSql = MergeHelper.UseParameters
                        ? text
                        : string.Format(text ?? String.Empty, 
                            MergeHelper.Database.ToParameterValues(parameters));
                    MergeHelper.AddStatement(updateSql, MergeHelper.UseParameters ? parameters : null);
                }

                offset = 0;
                if (MergeHelper.UseParameters && b)
                {
                    commandText = text;
                }
            }
            else
            {
                commandText ??= string.Empty;
                string? text;
                if (b)
                {
                    text = MergeHelper.Database.ProcessCommandText(commandText, MergeHelper.TableName,
                        MergeHelper.UseParameters, parameters);
                }
                else
                {
                    var array = GetArray(parameters);
                    text = string.Format(commandText, array);
                }

                var sql = MergeHelper.UseParameters
                    ? text
                    : string.Format(text,
                        MergeHelper.Database.ArrangeParameters(
                            parameters, MergeHelper.TableName, out _) ?? new object[0]);
                MergeHelper.AddStatement(sql, MergeHelper.UseParameters ? parameters : null);
                if (MergeHelper.UseParameters && b)
                {
                    commandText =
                        ParameterReplacerHelper.ReplaceToNoOffsetParameters(text,
                            MergeHelper.Values.Count - parameters?.Length ?? 0);
                }
                else if (oldText != null)
                {
                    commandText = oldText;
                }

                isSaved = 1;
                var logger = ((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger();
                if (logger?.IsEnabled(Microsoft.Extensions.Logging.LogLevel.Debug) ?? false)
                {
                    (Logger as System.Diagnostics.ILogger ?? new Logging.DapperLogger(
                        ((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger())).Log(DiagnosticLevel.Debug,
                        null, 
                        MergeHelper.Database.FormatSql(commandText,
                                                              MergeHelper.Database.ArrangeParameters(
                                                                  parameters, 
                                                                  MergeHelper.TableName,
                                                                  out _)), 
                                                              null);
                }
            }
        }

        return isSaved;
    }

    private object GetParameterValeAsString(object p, IDapperContext database)
    {
        return p is string ? $"'{p}'" : p is DateTime ? database.FormatDatetimeAsString((DateTime)p) : p;
    }

    public virtual bool ToUpdate(CollectionByName<DataColumn>? sourceDataTableColumns,
        DataTable? originalTableRow,
        CollectionWrapper<DataRow>? sourceDataTableRows, int index, Dictionary<string, bool>? allowDbNulls)
    {
        return true;
    }

    protected abstract DbParameter[]? InitializeCommandText(IDapperContext database, DataRow rowWithNewValues,
        DataRow? rowWithOriginalValues, string[]? columnsUsedInWhere, KeyValuePair<string, object>[]? 
            otherFieldValues, int counterIndex, ref int offset, ref string? commandText, 
        ref string[]? primaryKeys, out KeyValuePair<string, object>[]? columnValues, 
        out object?[]? parameterValues);

    protected bool InvokeProcessRowBeforeSave(DataRow rowWithNewValues, int rowIndex, string[]? primaryKeys,
        ref int offset,
        ProcessDataRowBeforeSave? processRowBeforeSave, DmlCommandType commandType, DbParameter[]? parameters)
    {
        var cancel = false;
        if (processRowBeforeSave != null)
        {
            cancel = processRowBeforeSave(rowWithNewValues, parameters, MergeHelper.TableName, commandType,
                rowIndex, primaryKeys);
            offset += parameters?.Length ?? 0;
        }

        return cancel;
    }

    private object[] GetArray(DbParameter[]? parameters)
    {
        var i = MergeHelper.Values.Count;
        var array = parameters?.Select(_ =>
        {
            var value = i;
            i++;
            return (object)$"{{{value}}}";
        }).ToArray();
        return array ?? new object[0];
    }
}