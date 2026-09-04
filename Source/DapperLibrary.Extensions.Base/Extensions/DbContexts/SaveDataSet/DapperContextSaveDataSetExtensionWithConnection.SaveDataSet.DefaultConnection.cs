using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Data;

namespace DapperLibrary.DbContexts;

public static class DapperContextSaveDataSetExtensionWithConnection
{
    extension(IDapperContext context)
    {
        public int SaveDataSet(DataSet dataSet, IRowPreProcessor? rowPreProcessor, int primaryKeySize,
            bool emptyTable,
            bool addDateSuffix = false)
        {
            return context[context.ConnectionStringToRead].SaveDataSet(dataSet,  
                rowPreProcessor, primaryKeySize, emptyTable, addDateSuffix);
        }

        public Task<int> SaveDataSetAsync(DataSet dataSet, IRowPreProcessor? rowPreProcessor, int primaryKeySize,
            bool emptyTable,  bool addDateSuffix = false)
        {
            return context[context.ConnectionStringToRead].SaveDataSetAsync(dataSet, rowPreProcessor, primaryKeySize,
                emptyTable, addDateSuffix);
        }
    }
}