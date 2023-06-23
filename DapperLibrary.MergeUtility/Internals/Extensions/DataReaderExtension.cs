using System.Data.Common;
using System.Data;
using DapperLibrary.Internals.Data.Helpers;

namespace DapperLibrary.Internals.Extensions;

public static class DataReaderExtension
{
    public static DataTable ToDataTable(this DbDataReader dataReader)
    {
        return dataReader.ToDataTable(true);
    }

    public static DataTable ToDataTable(this DbDataReader dataReader, bool closeDataReader)
    {
        return dataReader.ToDataTable(null, closeDataReader);
    }

    public static DataTable ToDataTable(this DbDataReader dataReader, string tableName, bool closeDataReader)
    {
        return DataReaderHelper.ToDataTable(dataReader, closeDataReader);
    }

}