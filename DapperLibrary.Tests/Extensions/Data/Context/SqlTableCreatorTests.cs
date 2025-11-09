using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.Tests.Helpers;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS8619 // Nullability of reference types in value doesn't match target type.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class SqlTableCreatorTests
{
    [Fact]
    public void GetCreateFromDataTableSql_WithValidArguments_ShouldReturnValidSql()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var tableName = "TestTable";
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(int));
        dataTable.Columns.Add("Column2", typeof(string));
        dataTable.PrimaryKey = new[] { dataTable.Columns["Column1"] };

        // Act
        var result = dapperContext.GetCreateTableFromDataTable(tableName, dataTable);
        dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public void SqlGetType_WithValidArguments_ShouldReturnValidSqlType()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataType = typeof(string);
        var columnSize = 255;
        var numericPrecision = 10;
        var numericScale = 2;

        // Act
        var result = dapperContext.GetDbTypeFromType(dataType, columnSize, numericPrecision, numericScale);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public void SqlGetType_WithDecimal_ShouldReturnValidSqlType()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataType = typeof(decimal);
        var columnSize = 0;
        var numericPrecision = 10;
        var numericScale = 2;

        // Act
        var result = dapperContext.GetDbTypeFromType(dataType, columnSize, numericPrecision, numericScale);

        // Assert
        Assert.True("decimal(10, 2)" == result.ToLower());
    }

    [Fact]
    public void SqlGetType_WithDouble_ShouldReturnValidSqlType()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataType = typeof(double);

        // Act
        var result = dapperContext.GetDbTypeFromType(dataType, 0, 0, 0);

        // Assert
        Assert.True("FLOAT" == result.ToUpper());
    }

    [Fact]
    public void SqlGetType_WithSingle_ShouldReturnValidSqlType()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var dataType = typeof(float);

        // Act
        var result = dapperContext.GetDbTypeFromType(dataType, 0, 0, 0);

        // Assert
        Assert.True("REAL" == result.ToUpper());
    }

    [Fact]
    public void SqlGetType_WithInvalidType_ShouldThrowException()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var invalidType = typeof(object);

        // Act & Assert
        Assert.Throws<DapperContextException>(() => dapperContext.GetDbTypeFromType(invalidType, 0, 0, 0));
    }

    [Fact]
    public void SqlGetType_WithDataColumn_ShouldReturnValidSqlType()
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var column = new DataColumn();

        // Act
        var result = dapperContext.GetDbTypeFromType(column);

        // Assert
        Assert.NotNull(result);
    }

}