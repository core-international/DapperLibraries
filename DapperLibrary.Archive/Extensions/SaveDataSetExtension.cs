using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Archive.Interfaces;
using DapperLibrary.Archive.Model;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Tasks;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Archive.Extensions;

public static partial class SaveDataSetExtension
{
    /// <summary>
    ///     Saves the data set.
    /// </summary>
    /// <param name="context">The dapper context.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="primaryKeySize">Size of the primary key.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="emptyTable">if set to <c>true</c> [empty table].</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> [add date suffix].</param>
    /// <returns></returns>
    public static int SaveDataSetWithConnection(this DapperContext context, DataSet dataSet,
        string connectionStringName,
        IRowPreProcessor? rowPreProcessor, int primaryKeySize, ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false)
    {
        return context.Run(() => context.SaveDataSetWithConnectionAsync(dataSet, connectionStringName, rowPreProcessor,
            primaryKeySize, archiveSetting, tableArchiver, emptyTable, logger, progressNotifier, addDateSuffix)).Result;
    }

    /// <summary>
    ///     Saves the data set.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataSet">The data set.</param>
    /// <param name="connectionStringName">Name of the connection string.</param>
    /// <param name="rowPreProcessor">The row pre processor.</param>
    /// <param name="primaryKeySize">The primaryKeySize.</param>
    /// <param name="archiveSetting">The archive setting.</param>
    /// <param name="tableArchiver">The table archiver.</param>
    /// <param name="emptyTable">The emptyTable.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="progressNotifier">The progress notifier.</param>
    /// <param name="addDateSuffix">if set to <c>true</c> adds the date suffix.</param>
    /// <returns></returns>
    public static async Task<int> SaveDataSetWithConnectionAsync(this DapperContext dapperContext, DataSet dataSet,
        string connectionStringName, IRowPreProcessor? rowPreProcessor, int primaryKeySize,
        ArchiveSetting archiveSetting,
        ITableArchiver? tableArchiver, bool emptyTable,
        ILogger? logger = null, IProgressNotifier? progressNotifier = null,
        bool addDateSuffix = false)
    {
        var n = 0;
        for (var i = 0; i < dataSet.Tables.Count; i++)
        {
            var saveDataTable = await dapperContext.SaveDataTableWithConnectionAsync(dataSet.Tables[i],
                connectionStringName,
                rowPreProcessor, primaryKeySize, emptyTable, archiveSetting, tableArchiver, logger, progressNotifier, addDateSuffix);
            n += saveDataTable;
            if (saveDataTable < 0)
            {
                return -1;
            }
        }

        return n;
    }
}