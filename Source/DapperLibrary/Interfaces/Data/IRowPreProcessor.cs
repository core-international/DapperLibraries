using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;

namespace DapperLibrary.Data;

public interface IRowPreProcessor
{
    Task PreProcessBeforeSaveAsync(DataTable? tableToProcess, IDapperContext dapperContext, string connectionStringName,
        IProgressNotifier? progressNotifier = null);
}