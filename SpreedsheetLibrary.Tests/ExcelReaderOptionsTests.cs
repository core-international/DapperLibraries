using Assert = NUnit.Framework.Assert;
using SpreadsheetLibrary.Excel;

namespace SpreedsheetLibrary.Tests;

#if NET35 || NET40
[TestFixture]
#endif
public class ExcelReaderOptionsTests
{
#if NET35 || NET40
    [Test]
#else
    [Test]
#endif
    public void Constructor_Should_Set_Default_Values()
    {
        // Act
        var options = new ExcelReaderOptions();

        // Assert
        Assert.AreEqual(ExcelReaderFormat.Xlsx, options.Format);
        Assert.IsTrue(options.RemoveEmptyRows);
        Assert.IsTrue(options.AllowDuplicateColumns);
        Assert.AreEqual(0, options.HeaderRowIndex);
        Assert.IsNull(options.MaxColumns);
    }

#if NET35 || NET40
    [Test]
#else
    [Test]
#endif
    public void Validate_Should_Throw_Exception_When_SheetName_And_SheetIndex_Are_Defined()
    {
        // Arrange
        var options = new ExcelReaderOptions
        {
            SheetName = "Sheet1",
            SheetIndex = 0
        };

        // Act & Assert
#if NET35 || NET40
        try
        {
            options.Validate();
            Assert.Fail();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e);
        }
#else
        Assert.Throws<ArgumentException>(() => options.Validate());
#endif
    }

#if NET35 || NET40
    public void Validate_Should_Not_Throw_Exception_When_Valid_Format()
    {
        Validate_Should_Not_Throw_Exception_When_Valid_Format(ExcelReaderFormat.Xlsx);
        Validate_Should_Not_Throw_Exception_When_Valid_Format(ExcelReaderFormat.Xls);
    }

    private void Validate_Should_Not_Throw_Exception_When_Valid_Format(ExcelReaderFormat format)
#else
    [TestCase(ExcelReaderFormat.Xlsx)]
    [TestCase(ExcelReaderFormat.Xls)]
    public void Validate_Should_Not_Throw_Exception_When_Valid_Format(ExcelReaderFormat format)
#endif
    {
        // Arrange
        var options = new ExcelReaderOptions
        {
            Format = format
        };

        // Act & Assert
        options.Validate();
    }

#if NET35 || NET40
    [Test]
#else
    [Test]
#endif
    public void Validate_Should_Throw_Exception_When_Invalid_Format()
    {
        // Arrange
        var options = new ExcelReaderOptions
        {
            Format = (ExcelReaderFormat)100 // Invalid value
        };

        // Act & Assert
#if NET35 || NET40
        try
        {
            options.Validate();
            Assert.Fail();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e);
        }
#else
        Assert.Throws<ArgumentException>(() => options.Validate());
#endif
    }

#if NET35 || NET40
    [Test]
#else
    [Test]
#endif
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

#if NET35 || NET40
    [Test]
#else
    [Test]
#endif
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