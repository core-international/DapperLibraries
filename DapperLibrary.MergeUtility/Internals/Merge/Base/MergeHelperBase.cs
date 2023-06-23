using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using CoreLibrary.Logging;
using CoreLibrary.Model.Enums.Logging;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Internals.Interfaces.Data;
using DapperLibrary.Internals.Interfaces.MergeUtility;
using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Merge.Base;

internal abstract class MergeHelperBase<TItem> : MergeHelperEventBase<TItem>, IMergeHelperBase
{
    private readonly StringBuilder _stringBuilder = new StringBuilder();

    internal MergeHelperBase(DapperContext database, IToSelectUtility toSelectUtility,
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

    public DapperContext Database { get; }

    public DataTable DataTable => TableNameWrapper.DataTable;

    public string DeleteFirstPart { get; set; }

    public string ValidUntil { get; set; }

    public bool DeleteNotExisting { get; set; }

    public bool ExecuteSqlImmediately { get; set; }

    public string GeneratedSql =>
        Database.FormatSql(Builder.ToString(), GeneratedValues);

    public object[] GeneratedValues => Values.ToArray();

    public int Offset { get; set; }

    public int RowsDeleted { get; internal set; }

    public int RowsInserted { get; internal set; }

    public int RowsUpdated { get; internal set; }

    public string TableName => TableNameWrapper.TableName;

    internal ITableNameWrapper TableNameWrapper { get; }

    internal IToSelectUtility ToSelectUtility { get; }

    public bool UseParameters { get; set; }

    public List<object> Values { get; } = new List<object>();

    public StringBuilder Builder => _stringBuilder;

    public abstract int Merge(params KeyValuePair<string, object>[] otherFieldValues);

    public bool UseCreateTableFromSelect { get; set; } = true;

    public abstract void AddEventHandlers(DapperContext database);

    public void AddStatement(string sqlPart, params object[] values)
    {
        if (Builder.Length > 0)
        {
            Builder.Append($"{Database.DatabaseModel.EndOfStatement}\n");
        }

        Builder.Append(sqlPart);
        if (values != null)
        {
            Values.AddRange(values);
        }
    }

    public int DeleteNonExistingRows()
    {
        ITableMetadata[] schemaFromSelect = new[] { new TableMetaData(Database.GetColumnNames(TableName).ToArray(), Database.GetPrimaryKeyColumnNames(TableName).ToArray()) };
        var tableName = TableNameWrapper.TableName;
        var where = string.IsNullOrEmpty(ValidUntil)
            ? string.Empty
            : $"WHERE {Database.EncloseInIdentifiers(ValidUntil)} IS NULL OR {Database.EncloseInIdentifiers(ValidUntil)}>={Database.ValueAsString(DateTime.Now.RoundToSeconds())}";
        var toSelectUtility = ToSelectUtility;
        var dataTable = DataTable;
        var useParameters = UseParameters;
        object[] values;
        var tableToSelect = DataTableToSelectExtender.TableToSelect(Database, ref schemaFromSelect, toSelectUtility,
            dataTable, tableName, useParameters, out values);
        string name = null;
        if (UseCreateTableFromSelect)
        {
            name = $"{TableNameWrapper.TableName}_Merge";

            if (ExecuteSqlImmediately)
            {
                Database.DropTableIfExists(name);
                Database.CreateTableAsSelect(name, ref tableToSelect, values);
            }
            else
            {
                Database.DatabaseModel.DumpedCommand = "";
                Database.PauseExecution = true;
                AddStatement(Database.DropTableIfExists(name));
                Database.CreateTableAsSelect(name, ref tableToSelect, values);
                AddStatement(tableToSelect);
                Database.DatabaseModel.DumpedCommand = "";
                Database.PauseExecution = false;
            }
        }

        string select = Database.DataTableToSelect(schemaFromSelect.FirstOrDefault(),
            Database.EncloseInIdentifiers(tableName), tableName,
            where, UseCreateTableFromSelect ? $"SELECT * FROM {name}" : tableToSelect);
        var commandText = string.Format(DeleteFirstPart, select);
        var initialOffset = Offset;
        var prepareCommandText = Database.PrepareCommandText(commandText, initialOffset, UseParameters);
        AddStatementAndLog(prepareCommandText, values);
        if (ExecuteSqlImmediately && DeleteNotExisting)
        {
            RowsDeleted = Database.SetData(prepareCommandText, values);
            DeleteMergeTable();
            return RowsDeleted;
        }

        Offset += values?.Length ?? 0;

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
                Database.DatabaseModel.DumpedCommand = "";
                Database.PauseExecution = true;
                AddStatement(Database.DropTableIfExists(name));
                Database.DatabaseModel.DumpedCommand = "";
                Database.PauseExecution = false;
            }
        }
    }

    internal void AddStatement(string updateSql, DbParameter[] parameters)
    {
        AddStatement(updateSql, Database.ToParameterValues(parameters) ?? new object[0]);
    }

    private void AddStatementAndLog(string commandText, params object[] values)
    {
        AddStatement(commandText, values);
        var logger = LoggerFactory.Instance.GetLogger();
        if (logger.MinimumLoggingLevel >= LoggingLevel.Debug)
        {
            logger.Debug(Database.FormatSql(commandText, values));
        }
    }

    private void DoAddEventHandlers(DapperContext database)
    {
        AddEventHandlers(database);
    }
}