using DapperLibrary.Data;
using DapperLibrary.DbContexts.Data;
using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Data.Statements;

namespace DapperLibrary.DbContexts.Initialization;

internal partial class DataAdapterInitializer
{
    public event EventHandler<DbCommandEventArgs>? GetDeleteCommand;
    
    public event EventHandler<DbCommandEventArgs>? GetInsertCommand;

    public event EventHandler<DbCommandEventArgs>? GetUpdateCommand;

    public async Task<DbDataAdapter> InitializeDataAdapterAsync(IDapperContext context,
        string connectionStringName,
        DataTable? dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        var dbConnection = ((DapperContext)context).CreateConnection(connectionStringName);
        var runAsync = ((DapperContext)context).Runner.ExecuteAsync(() => dbConnection.OpenConnectionAsync(((DapperContext)context).Runner));
        await runAsync;
        var dbCommand = dbConnection.CreateCommand();
        if (context.CommandTimeout != null)
        {
            dbCommand.CommandTimeout = context.CommandTimeout.Value;
        }
        var selectCommand = dbCommand;
        selectCommand.Transaction = ((DapperContext)context).Transaction;
        var dbDataAdapter = ((DapperContext)context).Factory.CreateDataAdapter();
        if (rowUpdatedHandler != null)
        {
            ((DapperContext)context).Factory.RowUpdated += new RowUpdatedEventHandler(rowUpdatedHandler).Factory_RowUpdated;
        }

        dbDataAdapter!.SelectCommand = selectCommand;
        if (dataTable != null)
        {
            selectCommand.CommandText = dataTable.ToSelect(context.DatabaseModel);
            var dbCommandBuilder = ((DapperContext)context).Factory.CreateCommandBuilder();
            dbCommandBuilder!.ConflictOption = overwriteChanges;
            dbCommandBuilder.DataAdapter = dbDataAdapter;
            var builder = dbCommandBuilder;
            dbDataAdapter.InsertCommand = builder.GetInsertCommand();
            dbDataAdapter.InsertCommand.Transaction = ((DapperContext)context).Transaction;
            if (dataTable.PrimaryKey.Length > 0)
            {
                dbDataAdapter.UpdateCommand = builder.GetUpdateCommand();
                dbDataAdapter.UpdateCommand.Transaction = ((DapperContext)context).Transaction;
                dbDataAdapter.DeleteCommand = builder.GetDeleteCommand();
                dbDataAdapter.DeleteCommand.Transaction = ((DapperContext)context).Transaction;
            }
            else
            {
                var createHelperInternal = new CreateStatement(context);
                dbCommand = dbConnection.CreateCommand();
                if (context.CommandTimeout != null)
                {
                    dbCommand.CommandTimeout = context.CommandTimeout.Value;
                }
                dbDataAdapter.UpdateCommand = dbCommand;
                dbDataAdapter.UpdateCommand.Transaction = ((DapperContext)context).Transaction;
                FieldProperties[]? parameters = null;
                if (dataTable != null)
                {
                    dbDataAdapter.UpdateCommand.CommandText = createHelperInternal.CreateUpdate(
                        context.DatabaseModel, dataTable.TableName,
                        dataTable.Columns.Cast<DataColumn>().Select(c => 
                            c.ColumnName).ToArray(),
                        dataTable.Columns.Cast<DataColumn>().Select(c => 
                            c.AutoIncrement).ToArray(), string.Empty,
                        out parameters);
                    FillParameters(parameters, dbDataAdapter.UpdateCommand);
                    dbCommand = dbConnection.CreateCommand();
                    if (context.CommandTimeout != null)
                    {
                        dbCommand.CommandTimeout = context.CommandTimeout.Value;
                    }
                    dbDataAdapter.DeleteCommand = dbCommand;
                    dbDataAdapter.DeleteCommand.Transaction = ((DapperContext)context).Transaction;
                    dbDataAdapter.DeleteCommand.CommandText = createHelperInternal.CreateDelete(
                        context.DatabaseModel, dataTable.TableName,
                        dataTable.Columns.Cast<DataColumn>().Select(c => 
                            c.ColumnName).ToArray(),
                        string.Empty, out parameters);
                }

                if (parameters != null)
                {
                    FillParameters(parameters, dbDataAdapter.DeleteCommand);
                }
            }
        }

        var dbCommandEventArgs =
            new DbCommandEventArgs(dbDataAdapter.InsertCommand ?? CreateCommand(context, dbConnection));
        GetInsertCommand?.Invoke(this, dbCommandEventArgs);
        dbDataAdapter.InsertCommand = dbCommandEventArgs.Command;
        var insertCommand = dbDataAdapter.InsertCommand;
        insertCommand?.Transaction = ((DapperContext)context).Transaction;

        dbCommandEventArgs = new DbCommandEventArgs(dbDataAdapter.UpdateCommand);
        GetUpdateCommand?.Invoke(this, dbCommandEventArgs);
        dbDataAdapter.UpdateCommand = dbCommandEventArgs.Command;
        var updateCommand = dbDataAdapter.UpdateCommand;
        updateCommand?.Transaction = ((DapperContext)context).Transaction;

        dbCommandEventArgs = new DbCommandEventArgs(dbDataAdapter.DeleteCommand);
        GetDeleteCommand?.Invoke(this, dbCommandEventArgs);
        dbDataAdapter.DeleteCommand = dbCommandEventArgs.Command;
        var deleteCommand = dbDataAdapter.DeleteCommand;
        deleteCommand?.Transaction = ((DapperContext)context).Transaction;

        return dbDataAdapter;
    }

    private static DbCommand CreateCommand(IDapperContext context, DbConnection dbConnection)
    {
        var dbCommand = dbConnection.CreateCommand();
        if (context.CommandTimeout != null)
        {
            dbCommand.CommandTimeout = context.CommandTimeout.Value;
        }
        return dbCommand;
    }

    private static void FillParameters(FieldProperties[] parameters, DbCommand updateCommand)
    {
        foreach (var nameFieldNameVersion in parameters)
        {
            var dbParameter = updateCommand.CreateParameter();
            dbParameter.ParameterName = nameFieldNameVersion.Name;
            dbParameter.SourceVersion = nameFieldNameVersion.Version;
            dbParameter.SourceColumn = nameFieldNameVersion.FieldName;
            updateCommand.Parameters.Add(dbParameter);
        }
    }
}