using System.Data;
using DapperLibrary.Data.Compare;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Compare;

public class AssertDataTableTests
{
    [Fact]
    public void IsEquivalent_Throws_Exception_When_Expected_Table_Is_Null_And_Actual_Table_Is_Not()
    {
        // Arrange
        DataTable? expected = null;
        var actual = new DataTable();

        // Act and Assert
        Assert.Throws<DataTableCompareException>(() => expected.IsEquivalent(actual));
    }

    [Fact]
    public void IsEquivalent_Throws_Exception_When_Actual_Table_Is_Null_And_Expected_Table_Is_Not()
    {
        // Arrange
        var expected = new DataTable();
        DataTable? actual = null;

        // Act and Assert
        Assert.Throws<DataTableCompareException>(() => expected.IsEquivalent(actual));
    }

    [Fact]
    public void IsEquivalent_Throws_Exception_When_Tables_Do_Not_Have_Same_Number_Of_Columns()
    {
        // Arrange
        var expected = new DataTable();
        expected.Columns.Add("Column1", typeof(int));

        var actual = new DataTable();
        actual.Columns.Add("Column1", typeof(int));
        actual.Columns.Add("Column2", typeof(string));

        // Act and Assert
        Assert.Throws<DataTableCompareException>(() => expected.IsEquivalent(actual));
    }

    [Fact]
    public void IsEquivalent_Throws_Exception_When_Column_Types_Do_Not_Match()
    {
        // Arrange
        var expected = new DataTable();
        expected.Columns.Add("Column1", typeof(int));

        var actual = new DataTable();
        actual.Columns.Add("Column1", typeof(string));

        // Act and Assert
        Assert.Throws<DataTableCompareException>(() => expected.IsEquivalent(actual));
    }

    [Fact]
    public void IsEquivalent_Throws_Exception_When_Cells_Are_Not_Equal()
    {
        // Arrange
        var expected = new DataTable();
        expected.Columns.Add("Column1", typeof(int));
        expected.Rows.Add(1);

        var actual = new DataTable();
        actual.Columns.Add("Column1", typeof(int));
        actual.Rows.Add(2);

        // Act and Assert
        Assert.Throws<DataTableCompareException>(() => expected.IsEquivalent(actual));
    }

    [Fact]
    public void IsEquivalent_Does_Not_Throw_Exception_When_Tables_Are_Equivalent()
    {
        // Arrange
        var expected = new DataTable();
        expected.Columns.Add("Column1", typeof(int));
        expected.Rows.Add(1);

        var actual = new DataTable();
        actual.Columns.Add("Column1", typeof(int));
        actual.Rows.Add(1);

        // Act and Assert
        expected.IsEquivalent(actual);
    }

    // Add more test cases as needed
}