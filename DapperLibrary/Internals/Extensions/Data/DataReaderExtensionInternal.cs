using System.Data;
using System.Threading.Tasks;

namespace DapperLibrary;

internal static class DataReaderExtensionInternal
{
    extension(IDataReader reader)
    {
        public Task CloseAsync()
        {
            reader.Close();
            return TaskEx.CompletedTask;
        }
    }

    extension(IDataReader reader)
    {
        public DataTable ToDataTable()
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

    extension(IDataReader reader)
    {
        public DataSet ToDataSet()
        {
            var dataSet = new DataSet();
            if (reader != null)
            {
                do
                {
                    var table = new DataTable();
                    table.Load(reader);
                    dataSet.Tables.Add(table);
                } while (reader.NextResult());
                reader.CloseDataReader();
            }

            return dataSet;
        }
    }
}