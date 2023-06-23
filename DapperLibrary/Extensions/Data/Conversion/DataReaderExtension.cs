using System.Data;
using System.Data.Common;
using DapperLibrary.Internals.Extensions;

namespace DapperLibrary.Extensions.Data.Conversion;

public static class DataReaderExtension
{
    public static DataTable ToDataTable(this DbDataReader? reader)
    {
        var table = new DataTable();
        if (reader != null)
        {
            table.Load(reader);
            reader.CloseDataReader();
        }

        return table;
    }

}