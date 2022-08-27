using System.Data;

namespace ExcelReaderTests.Utilities
{
    public static class DataTableExtensions
    {
        public static void AddRow(this DataTable dataTable, object[] rowData)
        {
            var row = dataTable.NewRow();
            row.ItemArray = rowData;
            dataTable.Rows.Add(row);
        }
    }
}