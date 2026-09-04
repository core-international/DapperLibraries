using DapperLibrary.DbContexts;
using DapperLibrary.Factory;
using Xunit;

namespace DapperLibrary.Tests.Model;

public class DapperContextDefaultsTests
{
    [Fact]
    public void Instance_ReturnsSingletonInstance()
    {
        // Act
        var instance1 = DapperContextDefaults.GetInstance(((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger());
        var instance2 = DapperContextDefaults.GetInstance(((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger());

        // Assert
        Assert.Same(instance1, instance2);
    }

    [Fact]
    public void ConnectionString_SetAndGet_ReturnsCorrectValue()
    {
        // Arrange
        var dapperContextDefaults = DapperContextDefaults.GetInstance(((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger());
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
        var dapperContextDefaults = DapperContextDefaults.GetInstance(((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger());
        var expectedProviderName = "TestProviderName";

        // Act
        dapperContextDefaults.ProviderName = expectedProviderName;
        var result = dapperContextDefaults.ProviderName;

        // Assert
        Assert.Equal(expectedProviderName, result);
    }
}