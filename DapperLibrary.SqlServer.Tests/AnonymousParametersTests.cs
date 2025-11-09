using System.Threading.Tasks;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.SqlServer.Tests;

public class AnonymousParametersTests
{
    [Fact]
    public async Task TestAnonymousParameters()
    {
        // Prepare
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        
        // Act
        var table=await dapperContext!.Operations.GetDataTableAsync("SELECT {?} Id UNION SELECT {?}", 1, 2);

        // Assert
        Assert.Equal(2, table!.Rows.Count);
        Assert.Equal(table.Rows[0]["Id"], 1);
        Assert.Equal(table.Rows[1]["Id"], 2);
    }

    [Fact]
    public async Task TestMixedParameters()
    {
        // Prepare
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        
        // Act
        var table=await dapperContext!.Operations.GetDataTableAsync("SELECT {?} Id UNION SELECT {1}", 1, 2);

        // Assert
        Assert.Equal(2, table!.Rows.Count);
        Assert.Equal(table.Rows[0]["Id"], 1);
        Assert.Equal(table.Rows[1]["Id"], 2);
    }

    [Fact]
    public async Task TestParameters()
    {
        // Prepare
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        
        // Act
        var table=await dapperContext!.Operations.GetDataTableAsync("SELECT {0} Id UNION SELECT {1}", 1, 2);

        // Assert
        Assert.Equal(2, table!.Rows.Count);
        Assert.Equal(table.Rows[0]["Id"], 1);
        Assert.Equal(table.Rows[1]["Id"], 2);
    }

    [Fact]
    public async Task TestEscapedAnonymousParameters()
    {
        // Prepare
        using var dapperContext = MockedSqlDapperContext.GetInstance();

        // Act
        var table = await dapperContext!.Operations.GetDataTableAsync("SELECT '\\{?}' Id UNION SELECT {?}", "1", 2);


        // Assert
        Assert.Equal(2, table!.Rows.Count);
        Assert.Equal(table.Rows[0]["Id"], "{?}");
        Assert.Equal(table.Rows[1]["Id"], "1");
    }

    [Fact]
    public async Task TestEscapedParameters()
    {
        // Prepare
        using var dapperContext = MockedSqlDapperContext.GetInstance();

        // Act
        var table = await dapperContext!.Operations.GetDataTableAsync("SELECT '\\{0}' Id UNION SELECT {0}", "1", 2);


        // Assert
        Assert.Equal(2, table!.Rows.Count);
        Assert.Equal(table.Rows[0]["Id"], "{0}");
        Assert.Equal(table.Rows[1]["Id"], "1");
    }
}