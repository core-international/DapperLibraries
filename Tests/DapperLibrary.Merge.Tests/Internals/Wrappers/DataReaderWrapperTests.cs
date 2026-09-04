using System.Data;
using System.Data.Common;
using DapperLibrary.Data.Wrappers;

namespace DapperLibrary.Merge.Tests.Wrappers;

public class DataReaderWrapperTests
{
    [Fact]
    public void Constructor_LoadsDataTableAndSetsTableName_WhenReaderHasRows()
    {
        // Arrange
        var source = new DataTable("MyTable");
        source.Columns.Add("Id", typeof(int));
        source.Columns.Add("Name", typeof(string));
        var row = source.NewRow();
        row["Id"] = 1;
        row["Name"] = "Alice";
        source.Rows.Add(row);

        using DbDataReader reader = source.CreateDataReader();

        // Act
        var wrapper = new DataReaderWrapper(reader, "MyTable");

        // Assert
        Assert.NotNull(wrapper.DataTable);
        Assert.Equal("MyTable", wrapper.TableName);
        Assert.Equal(1, wrapper.DataTable!.Rows.Count);
        Assert.Equal("Alice", wrapper.DataTable.Rows[0]["Name"]);
    }

    [Fact]
    public void ImplicitConversion_ToDataTable_ReturnsSameDataTableInstance()
    {
        // Arrange
        var source = new DataTable("T");
        source.Columns.Add("C", typeof(int));
        var r = source.NewRow();
        r["C"] = 42;
        source.Rows.Add(r);

        using var reader = source.CreateDataReader();
        var wrapper = new DataReaderWrapper(reader, "T");

        // Act
        DataTable? dt = wrapper; // implicit to DataTable

        // Assert
        Assert.Same(wrapper.DataTable, dt);
        Assert.Equal(42, dt!.Rows[0]["C"]);
    }

    [Fact]
    public void ImplicitConversion_ToDbDataReader_ReturnsReaderThatCanReadData()
    {
        // Arrange
        var source = new DataTable("T2");
        source.Columns.Add("Id", typeof(int));
        source.Columns.Add("Name", typeof(string));
        var r = source.NewRow();
        r["Id"] = 7;
        r["Name"] = "Bob";
        source.Rows.Add(r);

        using var reader = source.CreateDataReader();
        var wrapper = new DataReaderWrapper(reader, "T2");

        // Act
        using DbDataReader dbReader = wrapper; // implicit to DbDataReader

        // Assert - ensure the returned reader can enumerate rows and return expected values
        Assert.True(dbReader.Read());
        Assert.Equal(7, dbReader.GetInt32(0));
        Assert.Equal("Bob", dbReader.GetString(1));
        Assert.False(dbReader.Read()); // only one row
    }

    [Fact]
    public void Constructor_WithEmptyReader_SetsTableAndNullTableNameWhenPassedNull()
    {
        // Arrange
        var source = new DataTable();
        source.Columns.Add("Col", typeof(int));
        using var reader = source.CreateDataReader();

        // Act
        var wrapper = new DataReaderWrapper(reader, null);

        // Assert
        Assert.NotNull(wrapper.DataTable);
        Assert.Null(wrapper.TableName);
        Assert.Equal(0, wrapper.DataTable!.Rows.Count);
        Assert.Equal("Col", wrapper.DataTable.Columns[0].ColumnName);
    }
}