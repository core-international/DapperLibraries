using System.Data;
using DapperLibrary.Model;
using DataColumn = System.Data.DataColumn;
using DataRow = System.Data.DataRow;

namespace DapperLibrary.Merge.Tests.Model;

public class DataTableItemTests
{
    private static DataRow NewRowWithColumns(params (string Name, object? Value)[] cols)
    {
        var table = new DataTable();

        foreach (var c in cols)
            table.Columns.Add(new DataColumn(c.Name));

        var row = table.NewRow();

        foreach (var c in cols)
            row[c.Name] = c.Value ?? DBNull.Value;

        table.Rows.Add(row);

        return row;
    }

    [Fact]
    public void Indexer_ReturnsValue_WhenColumnExists()
    {
        var row = NewRowWithColumns(("Name", "John"), ("Age", 30));

        var item = new DataTableItem(row);

        var result = item["Name"];

        Assert.Equal("John", result);
    }

    [Fact]
    public void Indexer_PerformsCaseInsensitiveLookup()
    {
        var row = NewRowWithColumns(("USERNAME", "admin"));

        var item = new DataTableItem(row);

        var result = item["username"];

        Assert.Equal("admin", result);
    }

    [Fact]
    public void Indexer_ReturnsNull_WhenColumnDoesNotExist()
    {
        var row = NewRowWithColumns(("A", 1), ("B", 2));

        var item = new DataTableItem(row);

        var result = item["Missing"];

        Assert.Null(result);
    }

}