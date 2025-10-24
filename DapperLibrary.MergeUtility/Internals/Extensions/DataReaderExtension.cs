#if NET461
extern alias ms;
using DbDataReader = ms::System.Data.Common.DbDataReader;
using Data_DataTable = ms::System.Data.DataTable;
#else
using DbDataReader = System.Data.Common.DbDataReader;
using Data_DataTable = System.Data.DataTable;
#endif
using DapperLibrary.Data.Helpers;

namespace DapperLibrary.Extensions;

public static class DataReaderExtension
{
    public static Data_DataTable ToDataTable(this DbDataReader dataReader)
    {
        return dataReader.ToDataTable(true);
    }

    public static Data_DataTable ToDataTable(this DbDataReader dataReader, bool closeDataReader)
    {
        return dataReader.ToDataTable(null, closeDataReader);
    }

    public static Data_DataTable ToDataTable(this DbDataReader dataReader, string? tableName, bool closeDataReader)
    {
        var dataTable = DataReaderHelper.ToDataTable(dataReader, closeDataReader);
        dataTable.TableName = tableName;
        return dataTable;
    }

}