using System.Data;

namespace DapperLibrary.Extensions.Data
{
    /// <summary>
    ///     DataReaderExtension class
    /// </summary>
    public static class DataReaderExtension
    {
        /// <summary>
        ///     Converts to data table.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <returns>DataTable.</returns>
        public static DataTable ToDataTable(this IDataReader reader)
        {
            var table = new DataTable();
            table.Load(reader);
            reader.Close();
            return table;
        }
    }
}