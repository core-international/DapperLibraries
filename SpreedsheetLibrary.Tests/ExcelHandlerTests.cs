using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SpreadsheetLibrary.Npoi;
using Xunit;

namespace SpreedsheetLibrary.Tests;

public class ExcelHandlerTests
{
    [Fact]
    public void CreateNewWorkbook_Should_Create_XSSFWorkbook_When_IsXlsx_Is_True()
    {
        // Act
        IWorkbook workbook = ExcelHandler.CreateNewWorkbook(isXlsx: true);

        // Assert
        Assert.True(workbook is XSSFWorkbook);
    }

    [Fact]
    public void CreateNewWorkbook_Should_Create_HSSFWorkbook_When_IsXlsx_Is_False()
    {
        // Act
        IWorkbook workbook = ExcelHandler.CreateNewWorkbook(isXlsx: false);

        // Assert
        Assert.True(workbook is HSSFWorkbook);
    }

    [Theory]
    [InlineData("test.xlsx", true)]
    [InlineData("test.xls", false)]
    [InlineData("sample.xlsx", true)]
    [InlineData("data.xls", false)]
    [InlineData("", false)]
    public void IsXlsx_Should_Return_Correct_Result(string fileName, bool expectedIsXlsx)
    {
        // Act
        bool result = ExcelHandler.IsXlsx(fileName);

        // Assert
        Assert.Equal(expectedIsXlsx, result);
    }

    // Add more test cases to cover other scenarios
}