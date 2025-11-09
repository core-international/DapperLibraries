#if NET461
extern alias ms;
using DbDataReader = ms::System.Data.Common.DbDataReader;
using DataTable = ms::System.Data.DataTable;
#else
using DbDataReader = System.Data.Common.DbDataReader;
using DataTable = System.Data.DataTable;
#endif
using System.Collections.Generic;
using System.Linq;
using DapperLibrary.DbContexts;
using MergeHelperInternal = DapperLibrary.Merge.MergeHelperInternal;

namespace DapperLibrary;

public static class MergeHelper
{
    extension(IDapperContext instance)
    {
        public int MergeDataTable(DataTable? dataTable,
            params string[] primaryKeys)
        {
            return MergeDataTable(instance, dataTable, false, primaryKeys);
        }

        public int MergeDataTable(DataTable? dataTable, 
            bool deleteNonExisting, params string[] primaryKeys)
        {
            if (dataTable != null)
            {
                dataTable.PrimaryKey = primaryKeys.Select(n => dataTable.Columns[n]).ToArray();
                instance.CreateDataTableIfNotExists(dataTable);
                var mergeHelperInstance = CreateMergeHelper(instance, dataTable);
                ((MergeHelperInternal)mergeHelperInstance).DeleteNotExisting = deleteNonExisting;
                return mergeHelperInstance.Merge();
            }

            return 0;
        }

        public IMergeHelper CreateMergeHelper(DataTable? dataTable)
        {
            return new MergeHelperInternal(instance, dataTable);
        }

        public IMergeHelper CreateMergeHelper(KeyValuePair<string, object>[][] keyValuePairs,
            string? tableName)
        {
            return new MergeHelperInternal(instance, keyValuePairs, tableName);
        }

        public IMergeHelper CreateMergeHelper(DbDataReader dataReader, string? tableName)
        {
            return new MergeHelperInternal(instance, dataReader, tableName);
        }
    }
}