using System.Data;
using DapperLibrary.Internals.Data.Wrappers;
using DapperLibrary.Internals.Interfaces.Data;

namespace DapperLibrary.Internals.Data.ToSelectUtility;

internal class DataTableToSelectUtility : ToSelectUtilityBase
{
    private DataTableToSelectUtility(DataTable dataTable) : base(new DataTableWrapper(dataTable))
    {
    }

    public static IToSelectUtility GetInstance(DataTable dataTable)
    {
        return new DataTableToSelectUtility(dataTable);
    }

    public static string ToSelect(DataTable dataTable, bool selectIdentity, bool useIdentityInitializer,
        string[] columnNames)
    {
        return GetInstance(dataTable).ToSelect(null, out _, selectIdentity,
            useIdentityInitializer, false, columnNames);
    }
}