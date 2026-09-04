#if NET461
extern alias ms;
using DbParameter = ms::System.Data.Common.DbParameter;
using DataTable = ms::System.Data.DataTable;
#else
using DbParameter = System.Data.Common.DbParameter;
using DataTable = System.Data.DataTable;
#endif
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Extensions;
using DapperLibrary.Factory;
using DapperLibrary.Interfaces.Data;
using DapperLibrary.Interfaces.MergeUtility;
using DapperLibrary.Model;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Merge.Base;

internal abstract class MergeHelperBase<TItem> : MergeHelperEventBase<TItem>, IMergeHelperBase
{
    internal MergeHelperBase(IDapperContext database, IToSelectUtility toSelectUtility,
        ITableNameWrapper tableNameWrapper)
    {
        Database = database;
        ToSelectUtility = toSelectUtility;
        TableNameWrapper = tableNameWrapper;
        DeleteFirstPart = "DELETE {0}";
        ExecuteSqlImmediately = true;
        DeleteNotExisting = true;
        DoAddEventHandlers(database);
    }

    public IDapperContext Database { get; }

    public DataTable? DataTable => TableNameWrapper.DataTable;

    public string DeleteFirstPart { get; set; }

    public string? ValidUntil { get; set; }

    public bool DeleteNotExisting { get; set; }

    public bool ExecuteSqlImmediately { get; set; }

    public string? GeneratedSql =>
        Database.FormatSql(Builder.ToString(), GeneratedValues);

    public object[] GeneratedValues => Values.ToArray();

    public int Offset { get; set; }

    public int RowsDeleted { get; internal set; }

    public int RowsInserted { get; internal set; }

    public int RowsUpdated { get; internal set; }

    public string? TableName => TableNameWrapper.TableName;

    internal ITableNameWrapper TableNameWrapper { get; }

    internal IToSelectUtility ToSelectUtility { get; }

    public bool UseParameters { get; set; }

    public List<object> Values { get; } = new();

    public StringBuilder Builder { get; } = new();

    public abstract int Merge(params KeyValuePair<string, object>[] otherFieldValues);

    public bool UseCreateTableFromSelect { get; set; } = true;

    public abstract void AddEventHandlers(IDapperContext database);

    public void AddStatement(string? sqlPart, params object?[]? values)
    {
        if (Builder.Length > 0)
        {
            Builder.Append($"{Database.DatabaseModel.EndOfBatch}\n");
        }

        Builder.Append(sqlPart);
        if (values != null)
        {
            Values.AddRange(values!);
        }
    }

    public int DeleteNonExistingRows()
    {
        var dapperContext = ((DapperContext)Database);
        var dapperSchema = dapperContext.DapperSchema;
        ITableMetadata[]? schemaFromSelect = { new TableMetaData(
            dapperSchema.GetColumnNames(TableName).ToArray(), 
            dapperSchema.GetPrimaryKeyColumnNames(TableName).ToArray()) };
        var tableName = TableNameWrapper.TableName;
        var where = string.IsNullOrEmpty(ValidUntil)
            ? string.Empty
            : $"WHERE {dapperContext.DatabaseModel.EncloseInIdentifiers(ValidUntil)} IS NULL OR {dapperContext.DatabaseModel.EncloseInIdentifiers(
                ValidUntil)}>={dapperContext.MergeValueAsString(DateTime.Now.RoundToSeconds())}";
        var toSelectUtility = ToSelectUtility;
        var dataTable = DataTable;
        var useParameters = UseParameters;
        var (tableToSelect, values) = dapperContext.TableToSelect(ref schemaFromSelect, 
            toSelectUtility, dataTable, tableName, useParameters);
        string? name = null;
        if (UseCreateTableFromSelect)
        {
            name = $"{TableNameWrapper.TableName}_Merge";

            if (ExecuteSqlImmediately)
            {
                dapperContext.DropTableIfExists(name);
                if (values != null)
                {
                    dapperContext.CreateTableAsSelect(name, ref tableToSelect, values);
                }
            }
            else
            {
                dapperContext.DatabaseModel.DumpedCommand = string.Empty;
                dapperContext.PauseExecution = true;
                AddStatement(dapperContext.DropTableIfExists(name));
                if (values != null)
                {
                    dapperContext.CreateTableAsSelect(name, ref tableToSelect, values);
                }

                AddStatement(tableToSelect);
                dapperContext.DatabaseModel.DumpedCommand = string.Empty;
                dapperContext.PauseExecution = false;
            }
        }

        var select = dapperContext.DataTableToSelect(schemaFromSelect?.FirstOrDefault(),
            dapperContext.DatabaseModel.EncloseInIdentifiers(tableName), tableName,
            where, (UseCreateTableFromSelect ? $"SELECT * FROM {name}" : tableToSelect) ??
                   string.Empty);
        var commandText = string.Format(DeleteFirstPart, select);
        var initialOffset = Offset;
        var prepareCommandText = dapperContext.PrepareCommandText(commandText, initialOffset, UseParameters);
        if (values != null)
        {
            AddStatementAndLog(prepareCommandText, values);
            if (ExecuteSqlImmediately && DeleteNotExisting)
            {
                RowsDeleted = dapperContext.Operations.SetData(prepareCommandText, values);
                DeleteMergeTable();
                return RowsDeleted;
            }

            Offset += values.Length;
        }

        DeleteMergeTable();
        return RowsUpdated;
    }

    private void DeleteMergeTable()
    {
        string name;
        if (UseCreateTableFromSelect)
        {
            name = $"{TableNameWrapper.TableName}_Merge";

            if (ExecuteSqlImmediately)
            {
                Database.DropTableIfExists(name);
            }
            else
            {
                Database.DatabaseModel.DumpedCommand = string.Empty;
                Database.PauseExecution = true;
                AddStatement(Database.DropTableIfExists(name));
                Database.DatabaseModel.DumpedCommand = string.Empty;
                Database.PauseExecution = false;
            }
        }
    }

    internal void AddStatement(string? updateSql, DbParameter[]? parameters)
    {
        AddStatement(updateSql, Database.ToParameterValues(parameters));
    }

    private void AddStatementAndLog(string? commandText, params object?[] values)
    {
        AddStatement(commandText, values);
        var logger = ((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger();
        if (logger?.IsEnabled(LogLevel.Debug) ?? false)
        {
            (logger as System.Diagnostics.ILogger ?? new Logging.DapperLogger(((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger())).Log(DiagnosticLevel.Debug,
                null, Database.FormatSql(commandText, values), null);
        }
    }

    private void DoAddEventHandlers(IDapperContext database)
    {
        AddEventHandlers(database);
    }
}