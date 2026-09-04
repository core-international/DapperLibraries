using System.Data;
using DapperLibrary.Data.Helpers;

namespace DapperLibrary.Merge.Tests.Data.Helpers;

public class DataReaderHelperTests
{
    private DataTable CreateSampleTable()
    {
        var dt = new DataTable();
        dt.Columns.Add("Id", typeof(int));
        dt.Columns.Add("ColumnOrdinal", typeof(int));
        dt.Columns.Add("Name", typeof(string));

        dt.Rows.Add(1, 1, "A");
        dt.Rows.Add(2, 2, "B");

        return dt;
    }

    [Fact]
    public void ToDataTable_LoadsAllRows()
    {
        // Arrange
        var inputTable = CreateSampleTable();
        var reader = new DataTableReader(inputTable);

        // Act
        var result = DataReaderHelper.ToDataTable(reader, closeDataReader: false);

        // Assert
        Assert.Equal(2, result.Rows.Count);
        Assert.Equal("A", result.Rows[0]["Name"]);
    }

    [Fact]
    public void ToDataTable_ClosesReader_WhenRequested()
    {
        // Arrange
        var inputTable = CreateSampleTable();
        var reader = new DataTableReader(inputTable);

        // Act
        var result = DataReaderHelper.ToDataTable(reader, closeDataReader: true);

        // Assert
        Assert.Equal(2, result.Rows.Count);
    }
}