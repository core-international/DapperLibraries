using System.Threading.Tasks;
using DapperLibrary;

#pragma warning disable IDE0130
namespace System.Data;
#pragma warning restore IDE0130

public static class DataReaderExtension
{
    extension(IDataReader reader)
    {
        public Task CloseAsync()
        {
            return DataReaderExtensionInternal.CloseAsync(reader);
        }

        public DataTable ToDataTable()
        {
            return DataReaderExtensionInternal.ToDataTable(reader);
        }

        public DataSet ToDataSet()
        {
            return DataReaderExtensionInternal.ToDataSet(reader);
        }
    }
}