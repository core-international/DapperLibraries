using System.Data;
using System.Data.Common;

namespace DapperLibrary.Internals.Data.Helpers;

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