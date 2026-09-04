using System.Data;

#pragma warning disable CS8619 // Nullability of reference types in value doesn't match target type.

namespace DapperLibrary.Tests.Helpers.Fixtures;

public class DatabaseFixture : IDisposable
{
    public DatabaseFixture()
    {
        DataTable = new DataTable($"Temp{Guid.NewGuid().ToString().Replace("-", "")}");
        DataTable.Columns.Add("A");
        DataTable.Columns.Add("B");
        DataTable.Columns.Add("C");
        var dataRow = DataTable.NewRow();
        dataRow["A"] = "A";
        dataRow["b"] = "B";
        dataRow["c"] = "C";
        DataTable.Rows.Add(dataRow);
        DataTable.PrimaryKey = new[] { DataTable.Columns["A"], DataTable.Columns["B"] };
    }

    public DataTable? DataTable { get; set; }

    public void Dispose()
    {
    }
}