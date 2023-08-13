#if NET461
extern alias ms;

using DataTable = ms::System.Data.DataTable;
#else
using System.Data;
#endif
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces.MergeUtility;

namespace DapperLibrary.Merge.Injection;

internal class MergeHelperCreator : IMergeHelperCreator
{
    public IMergeHelper CreateMergeHelper(DapperContext database, DataTable? dataTable)
    {
        return new MergeHelperInternal(database, dataTable);
    }

}