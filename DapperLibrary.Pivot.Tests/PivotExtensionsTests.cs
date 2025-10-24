using System.Data;
using Xunit;

namespace DapperLibrary.Pivot.Tests;

[Collection("Non-Parallel Collection")]
public class PivotExtensionsTests
{
    [Fact]
    public void Pivot_WithNullDataTable_DoesNotReturnsNull()
    {
        // Arrange
        DataTable? sourceDatatable = null;
        string[] columnsAsPivotPrimaryKey = { "Column1" };

        // Act
        var result = sourceDatatable.Pivot(columnsAsPivotPrimaryKey);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public void Pivot_WithValidDataTable_ReturnsPivotedTable()
    {
        // Arrange
        DataTable sourceDatatable = new DataTable();
        sourceDatatable.Columns.Add("Column1");
        sourceDatatable.Columns.Add("Column2");
        string[] columnsAsPivotPrimaryKey = { "Column1" };

        DataRow row = sourceDatatable.NewRow();
        row["Column1"] = "Value1";
        row["Column2"] = "Value2";
        sourceDatatable.Rows.Add(row);

        // Act
        var result = sourceDatatable.Pivot(columnsAsPivotPrimaryKey);

        // Assert
        Assert.NotNull(result);
        // Additional asserts to verify the pivot logic
    }

    [Fact]
    public void Pivot_WithDataToPivot_ReturnsPivotedTable()
    {
        // Arrange
        DataTable dataTable = new DataTable();
        dataTable.Columns.Add("Column1");
        dataTable.Columns.Add("Column2");
        dataTable.Columns.Add("Column3");
        string[] columnsAsPivotPrimaryKey = { "Column1" };
        string[] columnsWithDataToPivot = { "Column2", "Column3" };

        DataRow row = dataTable.NewRow();
        row["Column1"] = "Value1";
        row["Column2"] = "Data2";
        row["Column3"] = "Data3";
        dataTable.Rows.Add(row);

        // Act
        var result = dataTable.Pivot(columnsWithDataToPivot, columnsAsPivotPrimaryKey);

        // Assert
        Assert.NotNull(result);
        // Additional asserts to verify the pivot logic
    }
}