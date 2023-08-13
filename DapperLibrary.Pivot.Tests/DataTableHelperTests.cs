using System.Data;
using Xunit;

namespace DapperLibrary.Pivot.Tests;

public class DataTableHelperTests
{
    [Fact]
    public void CreateDataTableFromRow_ShouldReturnDataTableWithSingleRow()
    {
        // Arrange
        var table = new DataTable();
        table.Columns.Add("Column1");
        var row = table.NewRow();
        row["Column1"] = "Value1";
        table.Rows.Add(row);

        // Act
        var result = row.CreateDataTableFromRow();

        // Assert
        Assert.Single(result.Rows);
        Assert.Equal("Value1", result.Rows[0]["Column1"]);
    }

    [Fact]
    public void DoClone_ShouldReturnClonedRow()
    {
        // Arrange
        var table = new DataTable();
        table.Columns.Add("Column1");
        var row = table.NewRow();
        row["Column1"] = "Value1";
        table.Rows.Add(row);

        // Act
        var clonedRow = row.DoClone(null);

        // Assert
        Assert.Equal(row["Column1"], clonedRow["Column1"]);
    }

    [Fact]
    public void FindRowsByTablePrimaryKeyValues_ShouldReturnMatchingRows()
    {
        // Arrange
        var table = new DataTable();
        table.Columns.Add("Column1");
        table.PrimaryKey = [table.Columns["Column1"]!];
        var row1 = table.NewRow();
        row1["Column1"] = "Value1";
        table.Rows.Add(row1);
        var row2 = table.NewRow();
        row2["Column1"] = "Value2";
        table.Rows.Add(row2);

        var searchRow = table.NewRow();
        searchRow["Column1"] = "Value1";

        // Act
        var result = table.FindRowsByTablePrimaryKeyValues(searchRow, table.PrimaryKey)!.ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal("Value1", result[0]["Column1"]);
    }
}