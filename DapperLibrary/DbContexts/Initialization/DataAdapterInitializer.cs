using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.DbContexts.Data;
using DapperLibrary.Statements;

namespace DapperLibrary.DbContexts.Initialization;

public partial class DataAdapterInitializer
{
    public event EventHandler<DbCommandEventArgs>? GetDeleteCommand;
    
    public event EventHandler<DbCommandEventArgs>? GetInsertCommand;

    public event EventHandler<DbCommandEventArgs>? GetUpdateCommand;

    public async Task<DbDataAdapter> InitializeDataAdapterWithConnectionAsync(IDapperContext context,
        string connectionStringName,
        DataTable? dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        var dbConnection = context.CreateConnection(connectionStringName);
        var runAsync = context.Runner.ExecuteAsync(() => DbConnectionUtility.OpenConnectionAsync(dbConnection, context.Runner));
        await runAsync;
        var selectCommand = dbConnection.CreateCommand();
        selectCommand.Transaction = context.Transaction;
        var dbDataAdapter = context.Factory.CreateDataAdapter();
        if (rowUpdatedHandler != null)
        {
            context.Factory.RowUpdated += new RowUpdatedEventContainer(rowUpdatedHandler).Factory_RowUpdated;
        }

        dbDataAdapter!.SelectCommand = selectCommand;
        if (dataTable != null)
        {
            selectCommand.CommandText = dataTable.ToSelect(context.DatabaseModel);
            var dbCommandBuilder = context.Factory.CreateCommandBuilder();
            dbCommandBuilder!.ConflictOption = overwriteChanges;
            dbCommandBuilder.DataAdapter = dbDataAdapter;
            var builder = dbCommandBuilder;
            dbDataAdapter.InsertCommand = builder.GetInsertCommand();
            dbDataAdapter.InsertCommand.Transaction = context.Transaction;
            if (dataTable.PrimaryKey.Length > 0)
            {
                dbDataAdapter.UpdateCommand = builder.GetUpdateCommand();
                dbDataAdapter.UpdateCommand.Transaction = context.Transaction;
                dbDataAdapter.DeleteCommand = builder.GetDeleteCommand();
                dbDataAdapter.DeleteCommand.Transaction = context.Transaction;
            }
            else
            {
                var createHelperInternal = new CreateHelper(context);
                dbDataAdapter.UpdateCommand = dbConnection.CreateCommand();
                dbDataAdapter.UpdateCommand.Transaction = context.Transaction;
                FieldProperties[]? parameters = null;
                if (dataTable != null)
                {
                    dbDataAdapter.UpdateCommand.CommandText = createHelperInternal.CreateUpdate(context.DatabaseModel,
                        dataTable.TableName,
                        dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray(),
                        dataTable.Columns.Cast<DataColumn>().Select(c => c.AutoIncrement).ToArray(), string.Empty,
                        out parameters);
                    FillParameters(parameters, dbDataAdapter.UpdateCommand);
                    dbDataAdapter.DeleteCommand = dbConnection.CreateCommand();
                    dbDataAdapter.DeleteCommand.Transaction = context.Transaction;
                    dbDataAdapter.DeleteCommand.CommandText = createHelperInternal.CreateDelete(context.DatabaseModel,
                        dataTable.TableName,
                        dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray(),
                        string.Empty, out parameters);
                }

                if (parameters != null)
                {
                    FillParameters(parameters, dbDataAdapter.DeleteCommand);
                }
            }
        }

        var dbCommandEventArgs =
            new DbCommandEventArgs(dbDataAdapter.InsertCommand ?? dbConnection.CreateCommand());
        GetInsertCommand?.Invoke(this, dbCommandEventArgs);
        dbDataAdapter.InsertCommand = dbCommandEventArgs.Command;
        var insertCommand = dbDataAdapter.InsertCommand;
        if (insertCommand != null)
        {
            insertCommand.Transaction = context.Transaction;
        }

        dbCommandEventArgs = new DbCommandEventArgs(dbDataAdapter.UpdateCommand);
        GetUpdateCommand?.Invoke(this, dbCommandEventArgs);
        dbDataAdapter.UpdateCommand = dbCommandEventArgs.Command;
        var updateCommand = dbDataAdapter.UpdateCommand;
        if (updateCommand != null)
        {
            updateCommand.Transaction = context.Transaction;
        }

        dbCommandEventArgs = new DbCommandEventArgs(dbDataAdapter.DeleteCommand);
        GetDeleteCommand?.Invoke(this, dbCommandEventArgs);
        dbDataAdapter.DeleteCommand = dbCommandEventArgs.Command;
        var deleteCommand = dbDataAdapter.DeleteCommand;
        if (deleteCommand != null)
        {
            deleteCommand.Transaction = context.Transaction;
        }

        return dbDataAdapter;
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