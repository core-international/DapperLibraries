using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class DapperExtensionTests
{
    private readonly IDapperContext? _context = TestDapperContext.GetInstance();

    [Fact]
    public void RemoveIdentifiers_Returns_Correct_Value()
    {
        // Act
        var result = _context?.DatabaseModel.RemoveIdentifiers("[TableName]");

        // Assert
        Assert.Equal("TableName", result);
    }

    [Fact]
    public void MakeList_Returns_Correct_List()
    {
        // Arrange
        var columns = new[] { new DataColumn("Column1"),new DataColumn("Column2"),new DataColumn("Column3") };

        // Act
        var result = _context?.DatabaseModel.MakeList(columns, 100);

        // Assert
        Assert.Equal("[Column1], [Column2], [Column3]", result);
    }
}