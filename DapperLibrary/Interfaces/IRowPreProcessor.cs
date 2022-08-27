using System.Data;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Interfaces;

/// <summary>
///     IRowPreProcessor interface.
/// </summary>
public interface IRowPreProcessor
{
    /// <summary>
    ///     Pre processes rows before saving them.
    /// </summary>
    /// <param name="dataTable">The data table.</param>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="logger">The logger.</param>
    void PreProcessBeforeSave(DataTable dataTable, DapperContext dapperContext, string connectionStringName,
        ILogger logger);
}