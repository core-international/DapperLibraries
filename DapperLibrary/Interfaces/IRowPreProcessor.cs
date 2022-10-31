using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
#if NETSTANDARD || NET45 || NET40 || NET5_0 || NET6_0
using ILogger = Microsoft.Extensions.Logging.ILogger;
#else
using ILogger = LoggerLibrary.Interfaces.ILogger;
#endif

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
    Task PreProcessBeforeSaveAsync(DataTable tableToProcess, DapperContext dapperContext, string connectionStringName,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null);
}