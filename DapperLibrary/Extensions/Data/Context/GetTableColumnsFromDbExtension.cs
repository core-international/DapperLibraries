using System;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Internals.Extensions;
using DapperLibrary.Model;
using DapperLibrary.Statements;
using DapperLibrary.Tasks;

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
///     GetExtension class.
/// </summary>
public static partial class GetTableColumnsFromDbExtension
{
    /// <summary>
    ///     Gets the table columns from database.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns></returns>
    public static DataColumnCollection? GetTableColumnsFromDbWithConnection(this DapperContext context,
        string connectionStringName, DataTable dataTable)
    {
        return context.Run(() => context.GetTableColumnsFromDbWithConnectionAsync(connectionStringName, dataTable)).Result;
    }

    /// <summary>
    ///     Gets the table columns from database.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns>DataColumnCollection.</returns>
    public static async Task<DataColumnCollection?> GetTableColumnsFromDbWithConnectionAsync(
        this DapperContext dapperContext,
        string connectionStringName, DataTable dataTable)
    {
        try
        {
            var dbConnection = dapperContext.CreateConnection(connectionStringName);
            var dbCommand = dbConnection.CreateCommand();
            dbCommand.CommandText = dataTable.ToSelect(dapperContext.DatabaseModel);
            await DbConnectionUtility.OpenConnectionAsync(dbConnection);
            using var dataReader = await dbCommand.ExecuteReaderAsync(CommandBehaviorContainer.Instance.CommandBehavior);
            var table = dataReader.ToDataTable();
            return table.Columns;
        }
        catch (Exception e)
        {
            if (dapperContext.ThrowExceptions)
            {
                throw new DapperContextException(e);
            }

            return null;
        }
    }
}