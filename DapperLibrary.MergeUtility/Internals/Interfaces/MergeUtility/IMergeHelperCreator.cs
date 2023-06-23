using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;

namespace DapperLibrary.Internals.Interfaces.MergeUtility;

internal interface IMergeHelperCreator
{
    IMergeHelper CreateMergeHelper(DapperContext database, DataTable dataTable);
}