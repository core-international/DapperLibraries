using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Internals;
using DapperLibrary.Model;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;

namespace DapperLibrary.DbContexts.Initialization;

public partial class DataAdapterInitializer
{
    public event EventHandler<DbCommandEventArgs>? GetDeleteCommand;
    public event EventHandler<DbCommandEventArgs>? GetInsertCommand;

    public event EventHandler<DbCommandEventArgs>? GetUpdateCommand;

    /// <summary>
    ///     Initializes the data adapter.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="overwriteChanges">The overwrite changes.</param>
    /// <param name="rowUpdatedHandler">The row updated handler.</param>
    /// <returns></returns>
    public DbDataAdapter InitializeDataAdapterWithConnection(DapperContext context,
        string connectionStringName,
        DataTable dataTable, ConflictOption overwriteChanges = ConflictOption.CompareAllSearchableValues,
        EventHandler<RowUpdatedEventArgs>? rowUpdatedHandler = null)
    {
        var dbConnection = context.CreateConnection(connectionStringName);
        context.Run(() => DbConnectionUtility.OpenConnectionAsync(dbConnection)).Wait();
        var dbCommand = dbConnection.CreateCommand();
        var dbDataAdapter = context.Factory.CreateDataAdapter();
        if (rowUpdatedHandler != null)
        {
            context.Factory.RowUpdated += new RowUpdatedContainer(rowUpdatedHandler).Factory_RowUpdated;
        }

        dbDataAdapter!.SelectCommand = dbCommand;
        dbCommand.CommandText = dataTable.ToSelect(context.DatabaseModel);
        var dbCommandBuilder = context.Factory.CreateCommandBuilder();
        dbCommandBuilder!.ConflictOption = overwriteChanges;
        dbCommandBuilder.DataAdapter = dbDataAdapter;
        var builder = dbCommandBuilder;
        dbDataAdapter.InsertCommand = builder.GetInsertCommand();
        if (dataTable.PrimaryKey.Length > 0)
        {
            dbDataAdapter.UpdateCommand = builder.GetUpdateCommand();
            dbDataAdapter.DeleteCommand = builder.GetDeleteCommand();
        }
        else
        {
            var createHelperInternal = new CreateHelperInternal(context);
            dbDataAdapter.UpdateCommand = dbConnection.CreateCommand();
            dbDataAdapter.UpdateCommand.CommandText = createHelperInternal.CreateUpdate(context.DatabaseModel,dataTable.TableName,
                dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray(),
                dataTable.Columns.Cast<DataColumn>().Select(c => c.AutoIncrement).ToArray(), "", out var parameters);
            FillParameters(parameters, dbDataAdapter.UpdateCommand);
            dbDataAdapter.DeleteCommand = dbConnection.CreateCommand();
            dbDataAdapter.DeleteCommand.CommandText = createHelperInternal.CreateDelete(context.DatabaseModel, dataTable.TableName,
                dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray(),
                "", out parameters);
            FillParameters(parameters, dbDataAdapter.DeleteCommand);
        }

        var dbCommandEventArgs =
            new DbCommandEventArgs(dbDataAdapter.InsertCommand ?? dbConnection.CreateCommand());
        GetInsertCommand?.Invoke(this, dbCommandEventArgs);
        dbDataAdapter.InsertCommand = dbCommandEventArgs.Command;
        dbCommandEventArgs = new DbCommandEventArgs(dbDataAdapter.UpdateCommand);
        GetUpdateCommand?.Invoke(this, dbCommandEventArgs);
        dbDataAdapter.UpdateCommand = dbCommandEventArgs.Command;
        dbCommandEventArgs = new DbCommandEventArgs(dbDataAdapter.DeleteCommand);
        GetDeleteCommand?.Invoke(this, dbCommandEventArgs);
        dbDataAdapter.DeleteCommand = dbCommandEventArgs.Command;

        return dbDataAdapter;
    }

    private static void FillParameters(NameFieldNameVersion[] parameters, DbCommand updateCommand)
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