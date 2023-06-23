using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Internals.Interfaces.MergeUtility;

namespace DapperLibrary.Internals.Merge.Injection;

internal class MergeHelperCreator : IMergeHelperCreator
{
    public IMergeHelper CreateMergeHelper(DapperContext database, DataTable dataTable)
    {
        return new MergeHelperInternal(database, dataTable);
    }

}