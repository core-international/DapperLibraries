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
    extension(DbDataReader dataReader)
    {
        public Data_DataTable ToDataTable()
        {
            return dataReader.ToDataTable(true);
        }

        public Data_DataTable ToDataTable(bool closeDataReader)
        {
            return dataReader.ToDataTable(null, closeDataReader);
        }

        public Data_DataTable ToDataTable(string? tableName, bool closeDataReader)
        {
            var dataTable = DataReaderHelper.ToDataTable(dataReader, closeDataReader);
            dataTable.TableName = tableName;
            return dataTable;
        }
    }
}