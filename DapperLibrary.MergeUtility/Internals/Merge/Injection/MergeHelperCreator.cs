#if NET461
extern alias ms;
using DataTable = ms::System.Data.DataTable;
#else
using DataTable = System.Data.DataTable;
#endif
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces.MergeUtility;

namespace DapperLibrary.Merge.Injection;

internal class MergeHelperCreator : IMergeHelperCreator
{
    public IMergeHelper CreateMergeHelper(IDapperContext database, DataTable? dataTable)
    {
        return new MergeHelperInternal(database, dataTable);
    }

}