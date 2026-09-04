using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Archive;

public static partial class SaveDataSetExtension
{
    extension(IDapperContext dapperContext)
    {
        public (int, string?[]) SaveDataSet(DataSet dataSet, IRowPreProcessor? rowPreProcessor,
            int primaryKeySize, ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, bool emptyTable,
            int chunkSize, bool addDateSuffix = false)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].SaveDataSet(dataSet, 
                rowPreProcessor,
                primaryKeySize, archiveSetting, tableArchiver, emptyTable, chunkSize, addDateSuffix);
        }

        public Task<(int, string?[])> SaveDataSetAsync(DataSet dataSet, IRowPreProcessor? rowPreProcessor, int primaryKeySize, 
            ArchiveSetting archiveSetting, ITableArchiver? tableArchiver, bool emptyTable, int chunkSize, bool addDateSuffix = false)
        {
            return dapperContext[dapperContext.ConnectionStringToRead].SaveDataSetAsync(dataSet, 
                rowPreProcessor, primaryKeySize, archiveSetting, tableArchiver, emptyTable, chunkSize, addDateSuffix);
        }
    }
}