#if NET461
extern alias ms;

using DataTable = ms::System.Data.DataTable;
#else
using System.Data;
#endif
using DapperLibrary.Data.Wrappers;
using DapperLibrary.Interfaces.Data;

namespace DapperLibrary.Data.ToSelectUtility;

internal class DataTableToSelectUtility : ToSelectUtilityBase
{
    private DataTableToSelectUtility(DataTable? dataTable) : base(new DataTableWrapper(dataTable))
    {
    }

    public static IToSelectUtility GetInstance(DataTable? dataTable)
    {
        return new DataTableToSelectUtility(dataTable);
    }

    public static string ToSelect(DataTable? dataTable, bool selectIdentity, bool useIdentityInitializer,
        string[] columnNames)
    {
        return GetInstance(dataTable).ToSelect(null, out _, selectIdentity,
            useIdentityInitializer, false, columnNames);
    }
}