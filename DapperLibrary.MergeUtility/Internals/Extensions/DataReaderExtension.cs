#if NET461
extern alias ms;

using DataTable = ms::System.Data.DataTable;
using DbDataReader = ms::System.Data.Common.DbDataReader;
#else
using System.Data;
using System.Data.Common;
#endif
using DapperLibrary.Data.Helpers;

namespace DapperLibrary.Extensions;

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

    public static DataTable ToDataTable(this DbDataReader dataReader, string? tableName, bool closeDataReader)
    {
        var dataTable = DataReaderHelper.ToDataTable(dataReader, closeDataReader);
        dataTable.TableName = tableName;
        return dataTable;
    }

}