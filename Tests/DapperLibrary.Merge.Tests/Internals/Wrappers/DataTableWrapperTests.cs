using System.Data;
using System.Data.Common;
using DapperLibrary.Data.Wrappers;

namespace DapperLibrary.Merge.Tests.Wrappers;

public class DataTableWrapperTests
{
    [Fact]
    public void Constructor_WithNull_Sets_Null_DataTable()
    {
        // Act
        var wrapper = new DataTableWrapper(null);

        // Assert
        Assert.Null(wrapper.DataTable);
        Assert.Null(wrapper.TableName);
    }

    [Fact]
    public void Constructor_WithDataTable_Sets_Instance_And_TableName()
    {
        // Arrange
        var dt = new DataTable("MyTable");
        dt.Columns.Add("Id", typeof(int));
        var row = dt.NewRow();
        row["Id"] = 1;
        dt.Rows.Add(row);

        // Act
        var wrapper = new DataTableWrapper(dt);

        // Assert
        Assert.Same(dt, wrapper.DataTable);
        Assert.Equal("MyTable", wrapper.TableName);
        Assert.Equal(1, wrapper.DataTable!.Rows.Count);
        Assert.Equal(1, wrapper.DataTable.Rows[0]["Id"]);
    }

    [Fact]
    public void Implicit_From_DataTable_To_Wrapper_Wraps_Same_Instance()
    {
        // Arrange
        var dt = new DataTable();
        dt.Columns.Add("C", typeof(int));
        var r = dt.NewRow();
        r["C"] = 42;
        dt.Rows.Add(r);

        // Act
        DataTableWrapper wrapper = dt; // implicit conversion

        // Assert
        Assert.Same(dt, wrapper.DataTable);
        Assert.Equal(42, wrapper.DataTable!.Rows[0]["C"]);
    }

    [Fact]
    public void Implicit_To_DataTable_Returns_Underlying_Instance()
    {
        // Arrange
        var dt = new DataTable();
        dt.Columns.Add("X", typeof(string));
        var r = dt.NewRow();
        r["X"] = "v";
        dt.Rows.Add(r);
        var wrapper = new DataTableWrapper(dt);

        // Act
        DataTable? extracted = wrapper; // implicit conversion

        // Assert
        Assert.Same(dt, extracted);
        Assert.Equal("v", extracted!.Rows[0]["X"]);
    }

    [Fact]
    public void Implicit_To_DbDataReader_Allows_Reading_Data()
    {
        // Arrange
        var dt = new DataTable();
        dt.Columns.Add("Id", typeof(int));
        dt.Columns.Add("Name", typeof(string));
        var r = dt.NewRow();
        r["Id"] = 7;
        r["Name"] = "Sam";
        dt.Rows.Add(r);

        var wrapper = new DataTableWrapper(dt);

        // Act & Assert
        using DbDataReader reader = wrapper; // implicit conversion
        Assert.True(reader.Read());
        Assert.Equal(7, reader.GetInt32(0));
        Assert.Equal("Sam", reader.GetString(1));
        Assert.False(reader.Read());
    }

    [Fact]
    public void Implicit_To_DbDataReader_WithNull_DataTable_Returns_EmptyReader()
    {
        // Arrange
        var wrapper = new DataTableWrapper(null);

        // Act
        using DbDataReader reader = wrapper;

        // Assert - reader over new empty table -> no rows and fieldcount == 0
        Assert.False(reader.Read());
        Assert.Equal(0, reader.FieldCount);
    }

    [Fact]
    public void Changing_DataTable_TableName_Is_Reflected_In_Wrapper_TableName()
    {
        // Arrange
        var dt = new DataTable("Initial");
        var wrapper = new DataTableWrapper(dt);

        // Act
        dt.TableName = "Updated";

        // Assert
        Assert.Equal("Updated", wrapper.TableName);
    }
}