using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context;

/// <summary>
///     GetExtension class.
/// </summary>
public static partial class GetTableColumnsFromDbExtension
{
    /// <summary>
    ///     Gets the table columns from database.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns>DataColumnCollection.</returns>
    public static DataColumnCollection? GetTableColumnsFromDb(this DapperContext dapperContext,
        DataTable dataTable)
    {
        return dapperContext.GetTableColumnsFromDbWithConnection(dapperContext.ConnectionStringToRead, dataTable);
    }

    /// <summary>
    ///     Gets the table columns from database asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataTable">The data table.</param>
    /// <returns>Task&lt;DataColumnCollection&gt;.</returns>
    public static Task<DataColumnCollection?> GetTableColumnsFromDbAsync(this DapperContext dapperContext,
        DataTable dataTable)
    {
        return GetTableColumnsFromDbWithConnectionAsync(dapperContext, dapperContext.ConnectionStringToRead, dataTable);
    }
}