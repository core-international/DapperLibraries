#if NET461
extern alias ms;
using DataTable = ms::System.Data.DataTable;
#else
using DataTable = System.Data.DataTable;
#endif
using DapperLibrary.DbContexts;

namespace DapperLibrary.Interfaces.MergeUtility;

internal interface IMergeHelperCreator
{
    IMergeHelper CreateMergeHelper(IDapperContext database, DataTable? dataTable);
}