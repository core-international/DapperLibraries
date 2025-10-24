using System.Configuration;
using DapperLibrary.Data;
using Xunit;

namespace DapperLibrary.Test.Model;

#if NET45 || NET461
extern alias ms;
using ConnectionStringSettings =ms::System.Configuration.ConnectionStringSettings;
#else
using ConnectionStringSettings=ConnectionStringSettings;
#endif

public class GenericConnectionModelTests
{
    [Fact]
    public void CreateInstance_NoArguments_ReturnsNewInstance()
    {
        // Arrange
        var genericConnectionModel = GenericConnectionModel.Instance;

        // Act
        var result = genericConnectionModel.CreateInstance();

        // Assert
        Assert.NotNull(result);
        Assert.IsType<ConnectionStringSettings>(result);
    }

    [Fact]
    public void CreateInstance_WithArguments_ReturnsNewInstance()
    {
        // Arrange
        var genericConnectionModel = GenericConnectionModel.Instance;
        var name = "TestConnection";
        var connectionString = "Data Source=TestDB;Integrated Security=True;";
        var providerName = "System.Data.SqlClient";

        // Act
        var result = genericConnectionModel.CreateInstance(name, connectionString, providerName);

        // Assert
        Assert.NotNull(result);
        Assert.IsType<ConnectionStringSettings>(result);
        Assert.Equal(name, result.Name);
        Assert.Equal(connectionString, result.ConnectionString);
        Assert.Equal(providerName, result.ProviderName);
    }

    [Fact]
    public void CreateInstance_WithTwoArguments_ReturnsNewInstance()
    {
        // Arrange
        var genericConnectionModel = GenericConnectionModel.Instance;
        var name = "TestConnection";
        var connectionString = "Data Source=TestDB;Integrated Security=True;";

        // Act
        var result = genericConnectionModel.CreateInstance(name, connectionString);

        // Assert
        Assert.NotNull(result);
        Assert.IsType<ConnectionStringSettings>(result);
        Assert.Equal(name, result.Name);
        Assert.Equal(connectionString, result.ConnectionString);
        Assert.NotNull(result.ProviderName); // ProviderName should be "" when not provided
    }
}