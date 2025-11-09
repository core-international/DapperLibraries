using DapperLibrary.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Data;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Tests.Helpers;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.SqlServer.Tests;

[Collection("Non-Parallel Collection")]
public class DataTableWithPositioningTests
{
    [Fact]
    public void TestCountMethod()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());

        // Act
        var rowCount = dataTableWithPositioning.Count();

        // Assert
        Assert.Equal(dataTableWithPositioning.Rows.Count, rowCount);
    }

    [Fact]
    public void TestDeleteMethod()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());

        // Act
        var deletedCount = dataTableWithPositioning.Delete();

        // Assert
        Assert.Equal(1, deletedCount); // Assuming no rows to delete initially
    }

    [Fact]
    public void TestDeleteMethodWithPosition()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());

        // Act
        var deletedCount = dataTableWithPositioning.Delete(0); // Assuming deleting the first row

        // Assert
        Assert.Equal(1, deletedCount); // Assuming no rows to delete initially
    }

    [Fact]
    public void TestSetAllowOverByMethod()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());

        // Act
        ((IPosition)dataTableWithPositioning).SetAllowOverBy(5);

        // Assert
        Assert.Equal(5, dataTableWithPositioning.AllowOverBy);
    }

    [Fact]
    public void Test_Save()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());
        dataBase.CreateDataTableIfNotExists(dataTableWithPositioning);
        var before = false;
        dataTableWithPositioning.BeforeSaveData += (_, _) => { before = true; };
        var after = false;
        dataTableWithPositioning.AfterSaveData += (_, _) => { after = true; };

        // Act
        var result = dataTableWithPositioning.Save();

        // Assert
        Assert.True(before);
        Assert.True(after);
        Assert.Equal(2, result);
    }

    [Fact]
    public void Test_MoveFirst()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());

        // Act
        var result = dataTableWithPositioning.MoveFirst();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Test_MoveLast()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());

        // Act
        var result = dataTableWithPositioning.MoveLast();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Test_MoveNext()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());

        // Act
        var result = dataTableWithPositioning.MoveNext();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Test_MovePrevious()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());

        // Act
        var result = dataTableWithPositioning.MovePrevious();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Test_MoveTo()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());
        var newPosition = 1;

        // Act
        var result = dataTableWithPositioning.MoveTo(newPosition);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Test_CancelEdit()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());

        // Act
        dataTableWithPositioning.BeginEdit();
        dataTableWithPositioning[0] = "Z";
        dataTableWithPositioning.CancelEdit();

        // Assert
        Assert.True(dataTableWithPositioning[0].ToString() != "Z");
    }

    [Fact]
    public void Test_EndEdit()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());

        // Act
        dataTableWithPositioning.BeginEdit();
        dataTableWithPositioning[0] = "Z";
        dataTableWithPositioning.EndEdit();

        // Assert
        Assert.True(dataTableWithPositioning[0].ToString() == "Z");
    }

    [Fact]
    public void Test_Find()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());
        var columnName = "ColumnName";
        object value = "SomeValue";

        // Act
        var result = dataTableWithPositioning.Find(columnName, value);

        // Assert
        Assert.True(result == -1);
    }

    [Fact]
    public void Test_FindKey()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTable = DataTableGetterHelper.GetDataTable();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(dataTable);
        var keyValues = new object[] { 1, "key" };
        dataBase.CreateDataTableIfNotExists(dataTableWithPositioning);

        // Act
        var result = dataTableWithPositioning.FindKey(keyValues);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void Test_Locate()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());
        dataBase.CreateDataTableIfNotExists(dataTableWithPositioning);
        var columnName = "ColumnName";
        object value = "SomeValue";

        // Act
        dataTableWithPositioning.Locate(columnName, value);

        // Assert
        Assert.True(dataTableWithPositioning.Position == dataTableWithPositioning.RowCount);
    }

    [Fact]
    public void Test_Delete()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());
        dataTableWithPositioning.PrimaryKey = new[] { dataTableWithPositioning.Columns[0] };
        dataBase.CreateDataTableIfNotExists(dataTableWithPositioning);
        dataTableWithPositioning.Save();
        dataTableWithPositioning.AutoSaveAsap = true;

        // Act
        var result = dataTableWithPositioning.Delete();

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public void Test_Delete_With_Position()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());
        dataTableWithPositioning.PrimaryKey = new[] { dataTableWithPositioning.Columns[0] };
        dataBase.CreateDataTableIfNotExists(dataTableWithPositioning);
        dataTableWithPositioning.Save();
        var position = 5;

        // Act
        var result = dataTableWithPositioning.Delete(position);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void Test_ColumnsContains()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());
        dataTableWithPositioning.Columns.Add("Column1");
        dataTableWithPositioning.Columns.Add("Column2");
        var columnName = "Column1";

        // Act
        var result = dataTableWithPositioning.ContainsColumn(columnName);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Test_Count_Rows()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());
        dataTableWithPositioning.AddNewRow();
        dataTableWithPositioning.Rows.Add(dataTableWithPositioning.NewRow());

        // Act
        var result = dataTableWithPositioning.Count(RowsCols.Rows);

        // Assert
        Assert.Equal(4,result);
    }


    [Fact]
    public void Test_Count_Columns()
    {
        // Arrange
        using var dataBase = MockedSqlDapperContext.GetInstance();
        var dataTableWithPositioning = dataBase.ToDataTableWithPositioning(DataTableGetterHelper.GetDataTable());
        dataTableWithPositioning.Columns.Add("Column1");
        dataTableWithPositioning.Columns.Add("Column2");

        // Act
        var result = dataTableWithPositioning.Count(RowsCols.Columns);

        // Assert
        Assert.Equal(8, result);
    }
}