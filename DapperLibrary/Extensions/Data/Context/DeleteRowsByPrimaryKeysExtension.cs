using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class DeleteRowsByPrimaryKeysExtension
{
    public static int DeleteRowsByPrimaryKeysWithConnection(this DapperContext context,
        string connectionStringName, DataTable dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        return context.Run(() => context
            .DeleteRowsByPrimaryKeysWithConnectionAsync(connectionStringName, dataTable, progressNotifier)).Result;
    }

    /// <summary>
    ///     Deletes the rows by primary keys.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    public static async Task<int> DeleteRowsByPrimaryKeysWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable,
        IProgressNotifier? progressNotifier = null)
    {
        DbCommand? dbCommand = null;
        try
        {
            var n = 0;
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            await DbConnectionUtility.OpenConnectionAsync(dbConnection);
            dbCommand = dbConnection.CreateCommand();
            var where = string.Empty;
            var i = 0;
            var values = new List<object>();
            var dataRowCollection = dataTable.Rows.Cast<DataRow>().ToArray();
            for (var index = 0; index < dataRowCollection.Length; index++)
            {
                progressNotifier?.SetProgress(index + 1, dataRowCollection.Length);
                var loadedEntityTableRow = dataRowCollection[index];
                var join = string.Join(" AND ", dataTable.PrimaryKey.Select(pk =>
                {
                    var argColumnName = pk.ColumnName;
                    var value = loadedEntityTableRow[pk];
                    values.Add(value);

                    var s = $"{dapperContext.EncloseInIdentifiers(argColumnName)}={{{i}}}";
                    i++;
                    return s;
                }).ToArray());
                where += string.IsNullOrEmpty(where) ? join : $" OR\n {join}";
                if ((index % SaveDataTableInChunksExtension.ChunkSize != 0 || index == 0) &&
                    index != dataTable.Rows.Count - 1)
                {
                    continue;
                }

                dbCommand.Parameters.Clear();
                if (string.IsNullOrEmpty(where))
                {
                    where = "0=1";
                }

                dbCommand.CommandText = $"DELETE FROM {dataTable.TableName} WHERE\n {where}";
                dbCommand.PrepareCommandParameters(dapperContext.ParameterModel, dbCommand.CommandText, values.ToArray());
                if (dapperContext.DumpCommand)
                {
                    dapperContext.DatabaseModel.DumpedCommand = dbCommand.DumpCommand();
                }
                n += await dbCommand.ExecuteNonQueryAsync();
                where = "";
                i = 0;
                values.Clear();
                progressNotifier?.SetProgress(index, dataTable.Rows.Count);
            }

            if (dapperContext.CommandBehaviorContainer.CommandBehavior != CommandBehavior.CloseConnection)
            {
                if (dapperContext.CommandBehaviorContainer.CommandBehavior != CommandBehavior.CloseConnection)
                {
                    dbConnection.CloseConnection();
                }
            }

            return n;

        }
        catch (Exception e)
        {
            if (dapperContext.ThrowExceptions)
            {
                throw new DapperContextException(dbCommand.DumpCommand(), e);
            }

            return -1;
        }
    }
}