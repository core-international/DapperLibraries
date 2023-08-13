using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.Data;

public interface IRowPreProcessor
{
    Task PreProcessBeforeSaveAsync(DataTable? tableToProcess, IDapperContext dapperContext, string connectionStringName,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null);
}