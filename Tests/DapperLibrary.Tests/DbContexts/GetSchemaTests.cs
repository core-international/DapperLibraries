using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Tests.DbContexts;

[Collection("Non-Parallel Collection")]
public class GetSchemaTests
{
    [Fact]
    public void GetIdentityColumnIndex_WhenIsIdentityColumnExists_ReturnsCorrectIndex()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        dataTable.Columns.Add("IsIdentity", typeof(bool));
        dataTable.Rows.Add(true); // Simulating a row with IsIdentity set to true
        using var dapperContext = TestDapperContext.GetInstance(dataTable);
        dapperContext?.CreateDataTableIfNotExists(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetIdentityColumnIndex(tableName);
        dapperContext?.DropTableIfExists(dataTable);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void GetIdentityColumnIndex_WhenIsIdentityColumnNotExists_ReturnsNegativeOne()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        dataTable.Columns.Add("IsIdentity", typeof(bool));
        dataTable.Rows.Add(false); // Simulating a row with IsIdentity set to false
        using var dapperContext = TestDapperContext.GetInstance(dataTable);
        dapperContext?.CreateDataTableIfNotExists(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetIdentityColumnIndex(tableName);
        dapperContext?.DropTableIfExists(dataTable);

        // Assert
        Assert.Equal(-1, result);
    }

    [Fact]
    public void GetPrimaryKeyColumnNames_WhenPrimaryKeyColumnsExist_ReturnsCorrectColumns()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        dataTable.Columns.Add("IsKey", typeof(bool));
        dataTable.Columns.Add("ColumnName", typeof(string));
        dataTable.Rows.Add(true, "ID"); // Simulating a row with IsKey set to true
        using var dapperContext = TestDapperContext.GetInstance(dataTable);
        dapperContext?.CreateDataTableIfNotExists(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetPrimaryKeyColumnNames(tableName);
        dapperContext?.DropTableIfExists(dataTable);

        // Assert
        Assert.Contains("ID", result ?? []);
    }

    [Fact]
    public void GetSchemaTable_ReturnsSchemaTable()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        dataTable.Columns.Add("ColumnName", typeof(string));
        dataTable.Columns.Add("ColumnOrdinal", typeof(int));
        dataTable.Rows.Add("ID", 1); // Simulating a row with column name "ID" and ordinal 1
        using var dapperContext = TestDapperContext.GetInstance(dataTable);
        dapperContext?.CreateDataTableIfNotExists(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetSchemaTable(tableName);
        dapperContext?.DropTableIfExists(dataTable);

        // Assert
        Assert.NotEmpty(result ?? []);
        Assert.Equal("ID", result?[0]?.ColumnName);
        Assert.Equal(1, result?[0]?.ColumnOrdinal);
    }

    [Fact]
    public void GetUniqueKeyColumnNames_WhenUniqueKeyColumnsExist_ReturnsCorrectColumns()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        dataTable.Columns.Add("IsUnique", typeof(bool));
        dataTable.Columns.Add("ColumnName", typeof(string));
        dataTable.Rows.Add(true, "Name"); // Simulating a row with IsUnique set to true
        using var dapperContext = TestDapperContext.GetInstance(dataTable);
        dapperContext?.CreateDataTableIfNotExists(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetUniqueKeyColumnNames(tableName);
        dapperContext?.DropTableIfExists(dataTable);

        // Assert
        Assert.Contains("Name", result ?? []);
    }

    [Fact]
    public void GetColumnNames_ReturnsColumnNames()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        dataTable.Columns.Add("ColumnName", typeof(string));
        dataTable.Rows.Add("ID"); // Simulating a row with column name "ID"
        dataTable.Rows.Add("Name"); // Simulating a row with column name "Name"
        using var dapperContext = TestDapperContext.GetInstance(dataTable);
        dapperContext?.CreateDataTableIfNotExists(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetColumnNames(tableName);
        dapperContext?.DropTableIfExists(dataTable);

        // Assert
        Assert.Contains("ID", result ?? []);
        Assert.Contains("Name", result ?? []);
    }

    [Fact]
    public void GetIdentityColumn_ReturnsIdentityColumn()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        dataTable.Columns.Add("IsIdentity", typeof(bool));
        dataTable.Columns.Add("ColumnName", typeof(string));
        dataTable.Rows.Add(true, "ID"); // Simulating a row with IsIdentity set to true and column name "ID"
        using var dapperContext = TestDapperContext.GetInstance(dataTable);
        dapperContext?.CreateDataTableIfNotExists(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetIdentityColumn(tableName);
        dapperContext?.DropTableIfExists(dataTable);

        // Assert
        Assert.Equal("ID", result);
    }

    [Fact]
    public void GetPrimaryKeyColumnNames_WhenNoPrimaryKeyColumns_ReturnsEmptyList()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        dataTable.Columns.Add("IsKey", typeof(bool));
        dataTable.Columns.Add("ColumnName", typeof(string));
        dataTable.Rows.Add(false, "ID"); // Simulating a row with IsKey set to false and column name "ID"
        using var dapperContext = TestDapperContext.GetInstance(dataTable);
        dapperContext?.CreateDataTableIfNotExists(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetPrimaryKeyColumnNames(tableName);
        dapperContext?.DropTableIfExists(dataTable);

        // Assert
        Assert.Empty(result ?? []);
    }

    [Fact]
    public void GetUniqueKeyColumnNames_WhenNoUniqueKeyColumns_ReturnsEmptyList()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        dataTable.Columns.Add("IsUnique", typeof(bool));
        dataTable.Columns.Add("ColumnName", typeof(string));
        dataTable.Rows.Add(false, "ID"); // Simulating a row with IsUnique set to false and column name "ID"
        using var dapperContext = TestDapperContext.GetInstance(dataTable);
        dapperContext?.CreateDataTableIfNotExists(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetUniqueKeyColumnNames(tableName);
        dapperContext?.DropTableIfExists(dataTable);

        // Assert
        Assert.Empty(result ?? []);
    }

    [Fact]
    public void GetSchemaTable_WhenNoColumns_ReturnsEmptyArray()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        using var dapperContext = TestDapperContext.GetInstance(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetSchemaTable(tableName);

        // Assert
        Assert.Empty(result ?? []);
    }

    [Fact]
    public void GetIdentityColumn_WhenNoIdentityColumn_ReturnsNull()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        dataTable.Columns.Add("IsIdentity", typeof(bool));
        dataTable.Columns.Add("ColumnName", typeof(string));
        dataTable.Rows.Add(false, "ID"); // Simulating a row with IsIdentity set to false and column name "ID"
        using var dapperContext = TestDapperContext.GetInstance(dataTable);
        dapperContext?.CreateDataTableIfNotExists(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetIdentityColumn(tableName);
        dapperContext?.DropTableIfExists(dataTable);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetSchemaTable_WhenTableNotExists_ReturnsEmptyArray()
    {
        // Arrange
        var tableName = "NonExistentTable";

        using var dapperContext = TestDapperContext.GetInstance(new DataTable(tableName));

        // Act
        var result = dapperContext?.DapperSchema.GetSchemaTable(tableName);

        // Assert
        Assert.Empty(result ?? []);
    }

    [Fact]
    public void GetSchemaTable_WithMultipleRows_ReturnsMultipleSchemaTables()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        dataTable.Columns.Add("ColumnName", typeof(string));
        dataTable.Columns.Add("ColumnOrdinal", typeof(int));
        dataTable.Rows.Add("ID", 1); // Simulating a row with column name "ID" and ordinal 1
        dataTable.Rows.Add("Name", 2); // Simulating a row with column name "Name" and ordinal 2
        using var dapperContext = TestDapperContext.GetInstance(dataTable);
        dapperContext?.CreateDataTableIfNotExists(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetSchemaTable(tableName);
        dapperContext?.DropTableIfExists(dataTable);

        // Assert
        Assert.Equal(2, result?.Length);
        Assert.Equal("ID", result?[0].ColumnName);
        Assert.Equal(1, result?[0].ColumnOrdinal);
        Assert.Equal("Name", result?[1].ColumnName);
        Assert.Equal(2, result?[1].ColumnOrdinal);
    }


    [Fact]
    public void GetSchemaTable_WhenNoRows_ReturnsEmptyArray()
    {
        // Arrange
        var tableName = $"TestTable{Guid.NewGuid().ToString().Replace("-", "")}";

        var dataTable = new DataTable(tableName);
        using var dapperContext = TestDapperContext.GetInstance(dataTable);

        // Act
        var result = dapperContext?.DapperSchema.GetSchemaTable(tableName);

        // Assert
        Assert.Empty(result ?? []);
    }

}