using System.Data;
using DapperLibrary.Data;
using DapperLibrary.Data.Manipulation;
using Xunit;

namespace DapperLibrary.Tests.Model;

public class TablePositionTests
{
    [Fact]
    public void Bof_NullDataTable_ReturnsFalse()
    {
        // Arrange
        var positionHelper = new TablePosition();

        // Act
        var result = positionHelper.Bof(null);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Bof_NonNullDataTableAndPositionIsZero_ReturnsTrue()
    {
        // Arrange
        var positionHelper = new TablePosition();
        var dataTable = new DataTable();
        dataTable.Columns.Add(Guid.NewGuid().ToString());
        dataTable.Rows.Add(dataTable.NewRow());
        positionHelper.SetPosition(dataTable, 0);

        // Act
        var result = positionHelper.Bof(dataTable);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Count_NullDataTable_ReturnsZero()
    {
        // Arrange
        var positionHelper = new TablePosition();

        // Act
        var result = positionHelper.Count(null);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void Delete_PositionLessThanZero_ReturnsZero()
    {
        // Arrange
        var positionHelper = new TablePosition();
        var dataTable = new DataTable();
        dataTable.Columns.Add(Guid.NewGuid().ToString());
        dataTable.Rows.Add(dataTable.NewRow());
        dataTable.Rows.Add(dataTable.NewRow());

        // Act
        var result = positionHelper.Delete(dataTable, -1);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void Delete_PositionGreaterThanRowCount_ReturnsZero()
    {
        // Arrange
        var positionHelper = new TablePosition();
        var dataTable = new DataTable();
        dataTable.Columns.Add(Guid.NewGuid().ToString());
        dataTable.Rows.Add(dataTable.NewRow());
        dataTable.Rows.Add(dataTable.NewRow());

        // Act
        var result = positionHelper.Delete(dataTable, 3);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void Eof_PositionWithinRowCount_ReturnsFalse()
    {
        // Arrange
        var positionHelper = new TablePosition();
        var dataTable = new DataTable();
        dataTable.Columns.Add(Guid.NewGuid().ToString());
        dataTable.Rows.Add(dataTable.NewRow());
        dataTable.Rows.Add(dataTable.NewRow());
        positionHelper.SetPosition(dataTable, 1);

        // Act
        var result = positionHelper.Eof(dataTable);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Eof_PositionBeyondRowCount_ReturnsTrue()
    {
        // Arrange
        var positionHelper = new TablePosition();
        var dataTable = new DataTable();
        dataTable.Columns.Add(Guid.NewGuid().ToString());
        dataTable.Rows.Add(dataTable.NewRow());
        dataTable.Rows.Add(dataTable.NewRow());
        positionHelper.SetPosition(dataTable, 3);

        // Act
        var result = positionHelper.Eof(dataTable);

        // Assert
        Assert.True(result);
    }

}