using System;
using System.Data;
using DapperLibrary.BaseTypes;
using NUnit.Framework;

namespace DapperLibrary.SqlServer.Test;

[TestFixture]
public class DataRowExtensionTests
{
    private DataTable CreateSampleDataTable()
    {
        var dataTable = new DataTable();
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        return dataTable;
    }

    [Test]
    public void ToString_ColumnExists_ReturnsStringValue()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();
        dataRow["Name"] = "John";

        // Act
        var result = dataRow.ToString("Name");

        // Assert
        Assert.That(result, Is.EqualTo("John"));
    }

    [Test]
    public void IsNullOrEmpty_ColumnExists_ReturnsFalse()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();
        dataRow["Name"] = "John";

        // Act
        var result = dataRow.IsNullOrEmpty("Name");

        // Assert
        Assert.IsFalse(result);
    }

    [Test]
    public void StartsWith_ColumnExists_ReturnsTrue()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();
        dataRow["Name"] = "John";

        // Act
        var result = dataRow.StartsWith("Name", "Jo");

        // Assert
        Assert.IsTrue(result);
    }

    [Test]
    public void GetValue_ColumnExists_ReturnsColumnValue()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();
        dataRow["Name"] = "John";

        // Act
        var result = dataRow.GetValue("Name");

        // Assert
        Assert.That(result, Is.EqualTo("John"));
    }

    [Test]
    public void GetValue_ColumnDoesNotExist_ReturnsNull()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();

        // Act
        var result = dataRow.GetValue("NonExistentColumn");

        // Assert
        Assert.IsNull(result);
    }

    [Test]
    public void SetValue_ColumnExists_SetsColumnValue()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();

        // Act
        dataRow.SetValue("Name", "John");

        // Assert
        Assert.That(dataRow["Name"], Is.EqualTo("John"));
    }

    [Test]
    public void SetValue_ColumnDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var dataTable = CreateSampleDataTable();
        var dataRow = dataTable.NewRow();

        // Act
        var result = dataRow.SetValue("NonExistentColumn", "Value");

        // Assert
        Assert.IsFalse(result);
    }

    [Test]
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
        Assert.That(result.Length, Is.EqualTo(2) ); // Assuming there are two columns in the sample data
        Assert.That(result[0], Is.EqualTo(DBNull.Value));
        Assert.That(result[1], Is.EqualTo(DBNull.Value));
    }

    [Test]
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
        Assert.That(result.Length, Is.EqualTo(2)); // Assuming there are two columns in the sample data
        Assert.That(result[0], Is.EqualTo(DBNull.Value));
        Assert.That(result[1], Is.EqualTo("John"));
    }
}