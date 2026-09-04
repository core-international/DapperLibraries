using System.Data;
using DapperLibrary.SqlServer.DbContexts;
using DapperLibrary.Tests.Helpers;
using Xunit;

#pragma warning disable CS8620 // Argument cannot be used for parameter due to differences in nullability.

namespace DapperLibrary.Tests.Extensions.Data.Manipulation;

public class DataTableExtensionInternalTests
{

    [Fact]
    public void RemoveEmptyColumns_RemovesEmptyColumns()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        dataTable.Columns.Add("Name2", typeof(string));
        dataTable.Rows.Add(1, "John");
        dataTable.Rows.Add(2, null);
        dataTable.Rows.Add(3, "");

        // Act
        dataTable.RemoveEmptyColumns();

        // Assert
        Assert.Equal(2, dataTable.Columns.Count);
        Assert.Equal("Id", dataTable.Columns[0].ColumnName);
    }

    [Fact]
    public void SetPrimaryKey_SetsPrimaryKey()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));

        // Act
        dataTable.SetPrimaryKey("Id");

        // Assert
        Assert.Single(dataTable.PrimaryKey);
        Assert.Equal("Id", dataTable.PrimaryKey[0].ColumnName);
    }

    [Fact]
    public void ToDataReader_ConvertsToDataReader()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        dataTable.Rows.Add(1, "John");
        dataTable.Rows.Add(2, "Doe");

        // Act
        var dataReader = dataTable.ToDataReader();

        // Assert
        Assert.NotNull(dataReader);
        Assert.IsType<DataTableReader>(dataReader);
    }

    [Fact]
    public void ToSelect_GeneratesSelectCommand()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.TableName = "Users";
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        dataTable.Rows.Add(1, "John");

        var databaseModel = new SqlDatabaseModel();
        var where = "Id = @Id";
        var values = new object[] { 1 };

        // Act
        var selectCommand = dataTable.ToSelect(databaseModel, where, values);

        // Assert
        const string expectedCommand = "select [Id], [Name] from [Users] where Id = @Id";
        Assert.Equal(expectedCommand, selectCommand);
    }
}