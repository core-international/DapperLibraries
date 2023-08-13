using System.Data;
using DapperLibrary.Test.Properties;

namespace DapperLibrary.Test.Helpers;

public static class TestDataTableHelper
{
    public const string? DataTableXml = "dataTable.xml";

    public static DataTable? GetDataTable()
    {
        var dataTable = new DataTable($"Temp{Guid.NewGuid().ToString().Replace("-", "")}");
        dataTable.Columns.Add("Id");
        dataTable.Columns.Add("Name");
        dataTable.PrimaryKey = new[] { dataTable.Columns[0] };
        return dataTable;
    }

    public static DataTable? GetEmptyDataTable()
    {
        var dataTable = new DataTable();
        return dataTable;
    }

    public static DataTable GetInMemoryDataTable()
    {
        var table = new DataTable("TestTable");
        table.Columns.Add("ID", typeof(int));
        table.Columns.Add("Name", typeof(string));

        for (int i = 1; i <= 15; i++)
        {
            table.Rows.Add(i, "Person" + i);
        }
        table.AcceptChanges();
        return table;
    }

    public static DataTable CreateDataTableWithChanges()
    {
        var table = TestDataTableHelper.GetInMemoryDataTable();

        // Modify data for testing changes
        table.Rows[0]["Name"] = "UpdatedName";
        table.Rows.Add(16, "NewPerson");
        table.Rows[1].Delete();

        return table;
    }

    public static IEnumerable<DataRow> CreateDataRows()
    {
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(int));
        dataTable.Columns.Add("Column2", typeof(string));
        var dataRow1 = dataTable.NewRow();
        dataRow1["Column1"] = 1;
        dataRow1["Column2"] = "Value1";
        var dataRow2 = dataTable.NewRow();
        dataRow2["Column1"] = 2;
        dataRow2["Column2"] = "Value2";
        return new List<DataRow> { dataRow1, dataRow2 };
    }

    public static DataTable? GetDataTableFromXml()
    {
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        if (File.Exists(DataTableXml))
        {
            File.Delete(DataTableXml!);
        }
        File.WriteAllText(DataTableXml!, Resources.DataTable);
        dataTable.ReadXml(DataTableXml!);
        return dataTable;
    }
}