using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Model.Tables;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetDataTableExtension
{
    /// <summary>
    ///     Gets the data table.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns></returns>
    public static DataTable? GetDataTableWithConnection(this DapperContext context, string connectionStringName,
        string commandText, ILogger? logger, params object[] values)
    {
        return DapperTask.Run(context, () => context.GetDataTableWithConnectionAsync(connectionStringName, commandText, logger, values)).Result;
    }

    /// <summary>
    ///     Gets a data table using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="logger"></param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable?> GetDataTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        string commandText, ILogger? logger, params object[] values)
    {
        var dataReader =
            await dapperContext.GetDataReaderWithConnectionAsync(connectionStringName, commandText, values);
        try
        {
            if (dataReader != null)
            {
                var dataTable = dataReader.ToDataTable();
                return dataTable;
            }

            return null;
        }
        catch (Exception e)
        {
            if (logger != null)
            {
                logger.LogError(e, e.Message);
            }

            if (dapperContext.ThrowExceptions)
            {
                throw new DapperContextException(e);
            }

            return null;
        }
        finally
        {
            dataReader?.Dispose();
        }
    }

    public static DataTable? ReadDataTableByPrimaryKeysWithConnection(this DapperContext dapperContext,
        string connectionStringToRead, DataTable sourceTable, ILogger? logger = null)
    {
        return dapperContext.Run(() => ReadDataTableByPrimaryKeysWithConnectionAsync(dapperContext,
            connectionStringToRead, sourceTable, logger)).Result;
    }

    public static async Task<DataTable?> ReadDataTableByPrimaryKeysWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringToRead, DataTable sourceTable, ILogger? logger = null)
    {
        var table = (TableHavingRowsWithNullValue)sourceTable;
        var columnNames = table.ColumnNames.Select(dapperContext.EncloseInIdentifiers).ToArray();
        var primaryKeyNames = table.PrimaryKeyNames.Select(dapperContext.EncloseInIdentifiers).ToArray();
        var rowWithNullValues = table.RowWithNullValues.ToArray();
        var rowsWhere = new string[rowWithNullValues.Length];
        var rowWhereValues = new object?[rowWithNullValues.Length * primaryKeyNames.Length];
        for (var r = 0; r < rowWithNullValues.Length; r++)
        {
            var offset = r * primaryKeyNames.Length;
            var rowWhere = new string[primaryKeyNames.Length];
            for (var c = 0; c < primaryKeyNames.Length; c++)
            {
                rowWhere[c] = $"{primaryKeyNames[c]}={{{r * primaryKeyNames.Length + c}}}";
                rowWhereValues[offset + c] = table[r, table.PrimaryKeyNames[c]];
            }

            rowsWhere[r] = $"({string.Join(" and ", rowWhere)})";
        }

        var strings = columnNames.Select(dapperContext.EncloseInIdentifiers).ToArray();
        var dataTable = await dapperContext.GetDataTableWithConnectionAsync(connectionStringToRead,
            $"select {string.Join(", ", strings)} from {dapperContext.EncloseInIdentifiers(sourceTable.TableName)} where {string.Join(" or ", rowsWhere)}",
            logger, rowWhereValues!);
        return dataTable;
    }
}