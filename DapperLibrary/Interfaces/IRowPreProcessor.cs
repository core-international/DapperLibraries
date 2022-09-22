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
    ///     Pre-processes before save.
    /// </summary>
    /// <param name="tableToProcess">The data table.</param>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    void PreProcessBeforeSave(DataTable tableToProcess, DapperContext dapperContext, string connectionStringName,
        ILogger? logger=null, IProgressNotifier? progressNotifier=null);
}