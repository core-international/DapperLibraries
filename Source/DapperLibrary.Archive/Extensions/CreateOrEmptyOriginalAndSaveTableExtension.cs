using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks.Wait;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Extensions.Archive;

public static partial class CreateOrEmptyOriginalAndSaveTableExtension
{
    extension(ICustomConnection customConnection)
    {
        public (int AffectedRows, string SqlStatement) CreateOrEmptyOriginalAndSaveTable(
            DataTable table, ConflictOption conflictOption, int primaryKeySize, 
            bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, int chunkSize,
            IRowPreProcessor? rowPreProcessor = null, bool addDateSuffix = false)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = customConnection.Context.Runner.ExecuteAsync(() => 
                customConnection.CreateOrEmptyOriginalAndSaveTableAsync(table,  
                    conflictOption, primaryKeySize, emptyTable, "1=1", new object[0], archiveSetting, 
                    tableArchiver,chunkSize, rowPreProcessor, addDateSuffix));
        
            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public (int AffectedRows, string SqlStatement) CreateOrEmptyOriginalAndSaveTable(
            DataTable table, ConflictOption conflictOption, int primaryKeySize, 
            bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting, 
            ITableArchiver? tableArchiver, int chunkSize, IRowPreProcessor? rowPreProcessor = null, 
            bool addDateSuffix = false)
        {
            using var blockingCall = BlockingCall.Enter();
            var runAsync = customConnection.Context.Runner.ExecuteAsync(() => 
                customConnection.CreateOrEmptyOriginalAndSaveTableAsync(table,  
                    conflictOption, primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver,
                    chunkSize, rowPreProcessor, addDateSuffix));

            WaiterContainer.Instance.Waiter.WaitForTask(runAsync);
            return runAsync.Result;
        }

        public async Task<(int AffectedRows, string SqlStatement)> CreateOrEmptyOriginalAndSaveTableAsync(
            DataTable table, ConflictOption conflictOption, int primaryKeySize,
            bool emptyTable, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, int chunkSize,
            IRowPreProcessor? rowPreProcessor = null,
            bool addDateSuffix = false)
        {
            return await customConnection.CreateOrEmptyOriginalAndSaveTableAsync(table, conflictOption, 
                primaryKeySize, emptyTable, string.Empty, new object[0], archiveSetting,
                tableArchiver, chunkSize, rowPreProcessor, addDateSuffix);
        }

        public async Task<(int AffectedRows, string SqlStatement)> CreateOrEmptyOriginalAndSaveTableAsync(
            DataTable table,
            ConflictOption conflictOption, int primaryKeySize,
            bool emptyTable, string where, object[] values, ArchiveSetting archiveSetting,
            ITableArchiver? tableArchiver, int chunkSize,
            IRowPreProcessor? rowPreProcessor = null,
            bool addDateSuffix = false)
        {
            if (addDateSuffix)
            {
                table.TableName += DateTime.Now.ToString("yyyyMMdd_hhmmss");
            }

            var dataTable = table.CloneWithName();
            var list = table.PrimaryKey.Select(p => p.ColumnName).ToList();
            if (dataTable != null)
            {
                dataTable.PrimaryKey =
                    dataTable.Columns.Cast<DataColumn>().Where(c => list.Contains(c.ColumnName)).ToArray();
                dataTable.LoadTableAsInsert(table.ToDataReader());

                var sql = await customConnection.CreateOrEmptyTableAsync(dataTable,
                    primaryKeySize, emptyTable, where, values, archiveSetting, tableArchiver, chunkSize);
                if (rowPreProcessor != null)
                {
                    customConnection.Context.DatabaseModel.Logger?.LogInformation($"Generating new UUIDs for table {dataTable.TableName}.");

                    await rowPreProcessor.PreProcessBeforeSaveAsync(dataTable, customConnection.Context, customConnection.ConnectionStringName);
                }

                var saveDataTable = await SaveChangesInDataTableInternal.SaveChangesInDataTableAsync(customConnection.Context, 
                    customConnection.ConnectionStringName, conflictOption, dataTable);

#pragma warning disable CS8619
                return (saveDataTable, sql);
#pragma warning restore CS8619
            }

            return (0, string.Empty);
        }
    }
}