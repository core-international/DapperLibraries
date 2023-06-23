using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace DapperLibrary.Interfaces;

public interface IRowPreProcessor
{
    Task PreProcessBeforeSaveAsync(DataTable tableToProcess, DapperContext dapperContext, string connectionStringName,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null);
}