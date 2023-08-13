using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SpreadsheetLibrary.Npoi;

namespace SpreedsheetLibrary.Tests;

#if NET35 || NET40
[TestFixture]
#endif
public class ExcelHandlerTests
{
#if NET35 || NET40
    [Test]
#else
    [Test]
#endif
    public void CreateNewWorkbook_Should_Create_XSSFWorkbook_When_IsXlsx_Is_True()
    {
        // Act
        IWorkbook workbook = ExcelHandler.CreateNewWorkbook(isXlsx: true);

        // Assert
        Assert.IsTrue(workbook is XSSFWorkbook);
    }

#if NET35 || NET40
    [Test]
#else
    [Test]
#endif
    public void CreateNewWorkbook_Should_Create_HSSFWorkbook_When_IsXlsx_Is_False()
    {
        // Act
        IWorkbook workbook = ExcelHandler.CreateNewWorkbook(isXlsx: false);

        // Assert
        Assert.IsTrue(workbook is HSSFWorkbook);
    }

#if NET35 || NET40
    [Test]
    public void IsXlsx_Should_Return_Correct_Result()
    {
        var items = new (string fileName, bool expectedIsXlsx)[]
        {
            new ("test.xlsx", true),
            new ("test.xls", false),
            new ("sample.xlsx", true),
            new ("data.xls", false),
            new ("", false)
        };
        foreach (var valueTuple in items)
        {
            IsXlsx_Should_Return_Correct_Result(valueTuple.fileName, valueTuple.expectedIsXlsx);
        }
    }
    public void IsXlsx_Should_Return_Correct_Result(string fileName, bool expectedIsXlsx)
#else
    [TestCase("test.xlsx", true)]
    [TestCase("test.xls", false)]
    [TestCase("sample.xlsx", true)]
    [TestCase("data.xls", false)]
    [TestCase("", false)]
    public void IsXlsx_Should_Return_Correct_Result(string fileName, bool expectedIsXlsx)
#endif
    {
        // Act
        bool result = ExcelHandler.IsXlsx(fileName);

        // Assert
        Assert.AreEqual(expectedIsXlsx, result);
    }

    // Add more test cases to cover other scenarios
}