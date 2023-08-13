#if NET461
extern alias ms;

using DataTable = ms::System.Data.DataTable;
#else
using System.Data;
#endif
using DapperLibrary.DbContexts;

namespace DapperLibrary.Interfaces.MergeUtility;

internal interface IMergeHelperCreator
{
    IMergeHelper CreateMergeHelper(DapperContext database, DataTable? dataTable);
}