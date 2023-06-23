using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using CoreLibrary.Extensions.WaitUtility;
using DapperLibrary.DbContexts;
using DapperLibrary.Exceptions;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Model.Tables;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class GetDataTableExtension
{
    public static DataTable? GetDataTableWithConnection(this DapperContext context, string connectionStringName,
        string commandText, ILogger? logger, params object[] values)
    {
        return context.RunAsync(() => context.GetDataTableWithConnectionAsync(connectionStringName, commandText, logger, values)).WaitForTask();
    }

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

            var dapperContextException = new DapperContextException(e);
            if (dapperContext.ThrowExceptions)
            {
                throw dapperContextException;
            }

            dapperContext.Exception = dapperContextException;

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
        return dapperContext.RunAsync(() => ReadDataTableByPrimaryKeysWithConnectionAsync(dapperContext,
            connectionStringToRead, sourceTable, logger)).WaitForTask();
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