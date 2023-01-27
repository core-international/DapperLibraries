using Microsoft.Extensions.Logging;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions.Data.Context;

public static partial class SaveDataSetExtension
{
    /// <summary>
    ///     Saves the data set.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="emptyTable">The emptyTable.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> adds the date suffix.</param>
    /// <returns></returns>
    public static int SaveDataSet(this DapperContext dapperContext, DataSet dataSet,
        IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false)
    {
        return dapperContext.SaveDataSetWithConnection(dataSet, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable,
            logger, progressNotifier, addDateSuffix);
    }

    /// <summary>
    ///     Saves the data set asynchronous.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns>Task&lt;System.Int32&gt;.</returns>
    public static Task<int> SaveDataSetAsync(this DapperContext dapperContext, DataSet dataSet,
        IRowPreProcessor? rowPreProcessor,
        int primaryKeySize, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false)
    {
        return dapperContext.SaveDataSetWithConnectionAsync(dataSet, dapperContext.ConnectionStringToRead, rowPreProcessor, primaryKeySize, emptyTable,
            logger, progressNotifier, addDateSuffix);
    }
}