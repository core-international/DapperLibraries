using DapperLibrary.DbContexts;
using Xunit;

namespace DapperLibrary.Test.Model;

public class DapperContextDefaultsTests
{
    [Fact]
    public void Instance_ReturnsSingletonInstance()
    {
        // Act
        var instance1 = DapperContextDefaults.Instance;
        var instance2 = DapperContextDefaults.Instance;

        // Assert
        Assert.Same(instance1, instance2);
    }

    [Fact]
    public void ConnectionString_SetAndGet_ReturnsCorrectValue()
    {
        // Arrange
        var dapperContextDefaults = DapperContextDefaults.Instance;
        var expectedConnectionString = "TestConnectionString";

        // Act
        dapperContextDefaults.ConnectionString = expectedConnectionString;
        var result = dapperContextDefaults.ConnectionString;

        // Assert
        Assert.Equal(expectedConnectionString, result);
    }

    [Fact]
    public void ProviderName_SetAndGet_ReturnsCorrectValue()
    {
        // Arrange
        var dapperContextDefaults = DapperContextDefaults.Instance;
        var expectedProviderName = "TestProviderName";

        // Act
        dapperContextDefaults.ProviderName = expectedProviderName;
        var result = dapperContextDefaults.ProviderName;

        // Assert
        Assert.Equal(expectedProviderName, result);
    }
}