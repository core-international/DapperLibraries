#if NET461
extern alias ms;
using DataTable = ms::System.Data.DataTable;
#else
using DataTable = System.Data.DataTable;
#endif
using DapperLibrary.Data.ToSelectUtility;
using DapperLibrary.Data.Wrappers;
using DapperLibrary.Interfaces.Data;

namespace DapperLibrary.Extensions;

internal static class ToSelectUtilityExtension
{
    extension(DataTable? dataTable)
    {
        public IToSelectUtility GetToSelectUtility()
        {
            return new ToSelectUtility(new DataTableWrapper(dataTable));
        }

        public string ToSelectStatement(bool selectIdentity, bool useIdentityInitializer,
            string[] columnNames)
        {
            return GetToSelectUtility(dataTable).ToSelect(null, selectIdentity,
                useIdentityInitializer, false, columnNames).Statement;
        }
    }
}