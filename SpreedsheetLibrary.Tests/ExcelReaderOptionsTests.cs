using SpreadsheetLibrary.Excel;
using Xunit;

namespace SpreedsheetLibrary.Tests;

public class ExcelReaderOptionsTests
{
    [Fact]
    public void Constructor_Should_Set_Default_Values()
    {
        // Act
        var options = new ExcelReaderOptions();

        // Assert
        Assert.Equal(ExcelReaderFormat.Xlsx, options.Format);
        Assert.True(options.RemoveEmptyRows);
        Assert.True(options.AllowDuplicateColumns);
        Assert.Equal(0, options.HeaderRowIndex);
        Assert.Null(options.MaxColumns);
    }

    [Fact]
    public void Validate_Should_Throw_Exception_When_SheetName_And_SheetIndex_Are_Defined()
    {
        // Arrange
        var options = new ExcelReaderOptions
        {
            SheetName = "Sheet1",
            SheetIndex = 0
        };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => options.Validate());
    }

    [Theory]
    [InlineData(ExcelReaderFormat.Xlsx)]
    [InlineData(ExcelReaderFormat.Xls)]
    public void Validate_Should_Not_Throw_Exception_When_Valid_Format(ExcelReaderFormat format)
    {
        // Arrange
        var options = new ExcelReaderOptions
        {
            Format = format
        };

        // Act & Assert
        options.Validate();
    }

    [Fact]
    public void Validate_Should_Throw_Exception_When_Invalid_Format()
    {
        // Arrange
        var options = new ExcelReaderOptions
        {
            Format = (ExcelReaderFormat)100 // Invalid value
        };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => options.Validate());
    }

    [Fact]
    public void Validate_Should_Not_Throw_Exception_When_SheetName_Is_Null()
    {
        // Arrange
        var options = new ExcelReaderOptions
        {
            SheetName = null,
            SheetIndex = 1
        };

        // Act & Assert
        options.Validate();
    }

    [Fact]
    public void Validate_Should_Not_Throw_Exception_When_Both_SheetName_And_SheetIndex_Are_Null()
    {
        // Arrange
        var options = new ExcelReaderOptions
        {
            SheetName = null,
            SheetIndex = null
        };

        // Act & Assert
        options.Validate();
    }

}