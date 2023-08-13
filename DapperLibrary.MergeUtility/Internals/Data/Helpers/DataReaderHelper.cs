#if NET461
extern alias ms;

using DataTable = ms::System.Data.DataTable;
using DbDataReader = ms::System.Data.Common.DbDataReader;
#else
using System.Data;
using System.Data.Common;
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