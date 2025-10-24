#if NET461
extern alias ms;
using DbDataReader = ms::System.Data.Common.DbDataReader;
using DataTable = ms::System.Data.DataTable;
#else
using DbDataReader = System.Data.Common.DbDataReader;
using DataTable = System.Data.DataTable;
#endif

namespace DapperLibrary.Data.Helpers;

internal static class DataReaderHelper
{
    public static DataTable ToDataTable(DbDataReader dataReader, bool closeDataReader)
    {
        var dataTable = new DataTable();
        dataTable.Load(dataReader);
        if (closeDataReader)
        {
            dataReader.Close();
        }

        return dataTable;
    }
}