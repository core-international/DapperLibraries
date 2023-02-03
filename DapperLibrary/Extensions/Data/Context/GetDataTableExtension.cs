using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Model.Tables;
using DapperLibrary.Tasks;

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
    public static DataTable GetDataTableWithConnection(this DapperContext context, string connectionStringName,
        string commandText, params object[] values)
    {
        return context.Run(() => context.GetDataTableWithConnectionAsync(connectionStringName, commandText, values)).Result;
    }

    /// <summary>
    ///     Gets a data table using the commandText.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>DataTable.</returns>
    public static async Task<DataTable> GetDataTableWithConnectionAsync(this DapperContext dapperContext,
        string connectionStringName,
        string commandText, params object[] values)
    {
        using DbDataReader dataReader =
            await dapperContext.GetDataReaderWithConnectionAsync(connectionStringName, commandText, values);
        var dataTable = dataReader.ToDataTable();
        return dataTable;
    }

    public static DataTable ReadDataTableByPrimaryKeys(this DapperContext dapperContext, DataTable sourceTable, string connectionStringToRead)
    {
        var table = (TableHavingRowsWithNullValue)sourceTable;
        var columnNames = Enumerable.ToArray<string>(table.ColumnNames.Select(dapperContext.EncloseInIdentifiers));
        var primaryKeyNames = Enumerable.ToArray<string>(table.PrimaryKeyNames.Select(dapperContext.EncloseInIdentifiers));
        var rowWithNullValues = table.RowWithNullValues.ToArray();
        var rowsWhere = new string[rowWithNullValues.Length];
        var rowWhereValues = new object?[rowWithNullValues.Length * primaryKeyNames.Length];
        for (int r = 0; r < rowWithNullValues.Length; r++)
        {
            int offset = r * primaryKeyNames.Length;
            string[] rowWhere = new string[primaryKeyNames.Length];
            for (int c = 0; c < primaryKeyNames.Length; c++)
            {
                rowWhere[c] = $"{primaryKeyNames[c]}={{{r * primaryKeyNames.Length + c}}}";
                rowWhereValues[offset + c] = table[r, table.PrimaryKeyNames[c]];
            }

            rowsWhere[r] = $"({string.Join(" and ", rowWhere)})";
        }

        var strings = columnNames.Select(dapperContext.EncloseInIdentifiers).ToArray<string>();
        var dataTable = dapperContext.GetDataTable(connectionStringToRead,
            $"select {string.Join(", ", strings)} from {dapperContext.EncloseInIdentifiers(sourceTable.TableName)} where {string.Join(" or ", rowsWhere)}",
            rowWhereValues!);
        return dataTable;
    }

}