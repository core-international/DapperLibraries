using System.Data;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.Test.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Manipulation;

public class ToDictionariesExtensionTests
{
    [Fact]
    public void ToDictionaries_FromDataReader_ReturnsCorrectDictionaries()
    {
        // Arrange
        var reader = CreateDataReader();

        // Act
        var dictionaries = reader.ToDictionaries();

        // Assert
        Assert.NotNull(dictionaries);
        var dictionaryList = new List<Map<string, object?>>(dictionaries);
        Assert.Equal(reader.FieldCount, dictionaryList.First().Count);
        Assert.Equal("Value1", dictionaryList.First()["Column1"]);
        Assert.Equal(2, dictionaryList.First()["Column2"]);
    }

    [Fact]
    public void ToDictionaries_FromDataTable_ReturnsCorrectDictionaries()
    {
        // Arrange
        var dataTable = CreateDataTable();

        // Act
        var dictionaries = dataTable.ToDictionaries();

        // Assert
        Assert.NotNull(dictionaries);
        var dictionaryList = new List<Map<string, object?>>(dictionaries);
        Assert.Equal(dataTable.Rows.Count, dictionaryList.Count);
        Assert.Equal("Value1", dictionaryList.First()["Column1"]);
        Assert.Equal(2, dictionaryList.First()["Column2"]);
    }

    private IDataReader CreateDataReader()
    {
        var reader = Substitute.For<IDataReader>();
        reader.FieldCount.Returns(2);
        reader.GetName(0).Returns("Column1");
        reader.GetName(1).Returns("Column2");
        reader.Read().Returns(true, false);
        reader["Column1"].Returns("Value1");
        reader["Column2"].Returns(2);
        return reader;
    }

    private DataTable? CreateDataTable()
    {
        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.Columns.Add("Column1", typeof(string));
        dataTable.Columns.Add("Column2", typeof(int));
        var dataRow = dataTable.NewRow();
        dataRow["Column1"] = "Value1";
        dataRow["Column2"] = 2;
        dataTable.Rows.Add(dataRow);
        return dataTable;
    }
}