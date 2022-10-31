using System.Collections.Generic;
using System.Data;
using System.Linq;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Statements;

namespace DapperLibrary.Extensions.Data.Conversion
{
    public static class DataTableConverter
    {
        /// <summary>
        ///     Converts to chunks.
        /// </summary>
        /// <param name="originalTable">The original table.</param>
        /// <param name="batchSize">Size of the batch.</param>
        /// <returns>List&lt;DataTable&gt;.</returns>
        public static List<DataTable> ToChunks(this DataTable originalTable, int batchSize)
        {
            var tables = new List<DataTable>();
            var i = 0;
            var j = 1;
            var newDt = originalTable.Clone();
            newDt.TableName = "Table_" + j;
            newDt.Clear();
            foreach (DataRow row in originalTable.Rows)
            {
                var newRow = newDt.NewRow();
                newRow.ItemArray = row.ItemArray;
                newDt.Rows.Add(newRow);
                i++;
                if (i == batchSize)
                {
                    tables.Add(newDt);
                    j++;
                    newDt = originalTable.Clone();
                    newDt.TableName = "Table_" + j;
                    newDt.Clear();
                    i = 0;
                }
            }

            if (newDt.Rows.Count > 0)
            {
                tables.Add(newDt);
                j++;
                newDt = originalTable.Clone();
                newDt.TableName = "Table_" + j;
                newDt.Clear();
            }

            return tables;
        }

        /// <summary>
        ///     Converts to data reader.
        /// </summary>
        /// <param name="table">The table.</param>
        /// <returns>IDataReader.</returns>
        public static IDataReader ToDataReader(this DataTable table)
        {
            return new DataTableReader(table);
        }

        /// <summary>
        /// Converts to select.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        /// <param name="where">The where.</param>
        /// <param name="values">The values.</param>
        /// <returns></returns>
        public static string ToSelect(this DataTable dataTable, string where = "0=1", params object[] values)
        {
            var columns = dataTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName.EncloseInIdentifiers())
                .ToArray();
            return ToSelect(dataTable, where, values, columns);
        }

        /// <summary>
        /// Converts to select.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        /// <param name="where">The where.</param>
        /// <param name="values">The values.</param>
        /// <param name="columns">The columns.</param>
        /// <returns></returns>
        public static string ToSelect(this DataTable dataTable, string where, object[] values, string[] columns)
        {
            return SelectCommandUtility.ToSelect(dataTable.TableName, where, values, columns);
        }
    }
}