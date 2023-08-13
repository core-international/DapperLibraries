using System.Data;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;
using DapperLibrary.Test.Helpers;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

public class DapperExtensionTests
{
    private readonly IDapperContext _context = TestDapperContext.GetInstance();

    [Fact]
    public void RemoveIdentifiers_Returns_Correct_Value()
    {
        // Act
        var result = _context.RemoveIdentifiers("[TableName]");

        // Assert
        Assert.Equal("TableName", result);
    }

    [Fact]
    public void MakeList_Returns_Correct_List()
    {
        // Arrange
        var columns = new[] { new DataColumn("Column1"),new DataColumn("Column2"),new DataColumn("Column3") };

        // Act
        var result = _context.MakeList(columns, 100);

        // Assert
        Assert.Equal("[Column1], [Column2], [Column3]", result);
    }
}