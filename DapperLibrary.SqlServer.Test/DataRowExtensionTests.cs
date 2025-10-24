using System;
using System.Data;
using DapperLibrary.BaseTypes;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class DataRowExtensionTests
{
    private DataTable CreateSampleDataTable()
    {
        var dataTable = new DataTable();
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        return dataTable;
    }

    [Fact]
    public void ToString_ColumnExists_ReturnsStringValue()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();
        dataRow["Name"] = "John";

        // Act
        var result = dataRow.ToString("Name");

        // Assert
        Assert.True(result == ("John"));
    }

    [Fact]
    public void IsNullOrEmpty_ColumnExists_ReturnsFalse()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();
        dataRow["Name"] = "John";

        // Act
        var result = dataRow.IsNullOrEmpty("Name");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void StartsWith_ColumnExists_ReturnsTrue()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();
        dataRow["Name"] = "John";

        // Act
        var result = dataRow.StartsWith("Name", "Jo");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void GetValue_ColumnExists_ReturnsColumnValue()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();
        dataRow["Name"] = "John";

        // Act
        var result = dataRow.GetValue("Name");

        // Assert
        Assert.True(result == ("John"));
    }

    [Fact]
    public void GetValue_ColumnDoesNotExist_ReturnsNull()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();

        // Act
        var result = dataRow.GetValue("NonExistentColumn");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void SetValue_ColumnExists_SetsColumnValue()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();

        // Act
        dataRow.SetValue("Name", "John");

        // Assert
        Assert.True(dataRow["Name"] == ("John"));
    }

    [Fact]
    public void SetValue_ColumnDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();

        // Act
        var result = dataRow.SetValue("NonExistentColumn", "Value");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void GetOriginalItemArray_ColumnDoesNotExist_ReturnsArrayWithDBNullValues()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();
        dataTable.Rows.Add(dataRow);
        dataTable.AcceptChanges();

        // Act
        var result = dataRow.GetOriginalItemArray();

        // Assert
        Assert.True(result.Length == (2) ); // Assuming there are two columns in the sample data
        Assert.True(result[0] == (DBNull.Value));
        Assert.True(result[1] == (DBNull.Value));
    }

    [Fact]
    public void GetOriginalItemArray_ReturnsOriginalItemArray()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();
        dataRow["Name"] = "John";
        dataTable.Rows.Add(dataRow);
        dataTable.AcceptChanges();

        // Act
        var result = dataRow.GetOriginalItemArray();

        // Assert
        Assert.True(result.Length == (2)); // Assuming there are two columns in the sample data
        Assert.True(result[0] == (DBNull.Value));
        Assert.True(result[1] == ("John"));
    }
}