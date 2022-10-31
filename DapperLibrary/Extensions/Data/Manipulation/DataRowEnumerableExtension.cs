using System.Collections.Generic;
using System.Data;

namespace DapperLibrary.Extensions.Data.Manipulation
{
    public static class DataRowEnumerableExtension
    {
        /// <summary>
        /// Copies the data in a data table with a name.
        /// </summary>
        /// <param name="dataRows">The data rows.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <returns></returns>
        public static DataTable CopyToDataTableWithName(this IEnumerable<DataRow> dataRows, string tableName)
        {
            var dataTable = dataRows.CopyToDataTable();
            dataTable.TableName = tableName;
            return dataTable;
        }

    }
}
