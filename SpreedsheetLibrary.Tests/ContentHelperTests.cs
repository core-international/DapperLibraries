using System.Reflection;
using SpreadsheetLibrary.BaseTypes;
using SpreadsheetLibrary.Excel;
using Xunit;

namespace SpreedsheetLibrary.Tests;

public class ContentHelperTests
{
    [Fact]
    public void GetLength_Should_Return_File_Length()
    {
        // Arrange
        var fileInfoMock = new FileInfo(Assembly.GetExecutingAssembly().Location);
        var contentHelper = new ContentHelper(fileInfoMock);

        // Act
        long length = contentHelper.GetLength();

        // Assert
        Assert.True(length>0);
    }

    [Theory]
    [InlineData(true, ExcelReaderFormat.Xlsm)]
    [InlineData(false, ExcelReaderFormat.Xlsx)]
    public void IsXlsm_Should_Return_Correct_Result(bool expectedResult, ExcelReaderFormat format)
    {
        // Arrange
        var fileInfoMock = new FileInfo($"test.{format}");
        var contentHelper = new ContentHelper(fileInfoMock);

        // Act
        bool result = contentHelper.IsXlsm();

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(true, ExcelReaderFormat.Xlsx)]
    [InlineData(false, ExcelReaderFormat.Xlsm)]
    public void IsXlsx_Should_Return_Correct_Result(bool expectedResult, ExcelReaderFormat format)
    {
        // Arrange
        var fileInfoMock = new FileInfo($"test.{format}");
        var contentHelper = new ContentHelper(fileInfoMock);

        // Act
        bool result = contentHelper.IsXlsx();

        // Assert
        Assert.Equal(expectedResult, result);
    }
}