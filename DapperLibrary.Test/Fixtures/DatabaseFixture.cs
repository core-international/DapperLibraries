using System.Data;

namespace DapperLibrary.Test.Fixtures;

public class DatabaseFixture : IDisposable
{
    public DatabaseFixture()
    {
        DataTable = new DataTable("Temp");
        DataTable.Columns.Add("A");
        DataTable.Columns.Add("B");
        DataTable.Columns.Add("C");
        var dataRow = DataTable.NewRow();
        dataRow["A"] = "A";
        dataRow["b"] = "B";
        dataRow["c"] = "C";
        DataTable.Rows.Add(dataRow);
        DataTable.PrimaryKey = new[] { DataTable.Columns["A"], DataTable.Columns["B"] }!;
    }

    public DataTable DataTable { get; set; }

    public void Dispose()
    {
        // clean up test data from the database
    }
}