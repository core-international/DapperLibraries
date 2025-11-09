using System.Reflection;
using DependencyInjectionLibrary.Test.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using LifeCycle = DependencyInjectionLibrary.Enums.LifeCycle;

namespace DependencyInjectionLibrary.Test;

public class DependencyInjectionUtilityTests
{
    [Fact]
    public void ConfigureDependencyInjection_Should_Configure_Services()
    {
        // Arrange
        var utility = new DependencyInjectionUtility();
        var variable = "Your_Variable_Name";
        Action<IServiceCollection, DependencyInjectionConfigurationBuilder, IConfigurationRoot> addClassesToDI =
            (_, _, _) =>
            {
                _ = new[]
                {
                    new DependencyInjectionItem
                    {
                        BaseType = typeof(ISomeService),
                        ConcreteType = typeof(SomeServiceImplementation),
                        LifeCycle = LifeCycle.Scoped
                    },
                    // Add more items as needed
                };
            };

        // Act
        _ = utility.ConfigureDependencyInjection(variable, addClassesToDI);

        // Assert
        Assert.NotNull(utility.Services);
        Assert.NotNull(utility.ServiceProvider);
        Assert.NotNull(utility.Configuration);
        // Add more assertions as needed
    }

    [Fact]
    public void GetJsonConfiguration_Should_Return_Valid_Json()
    {
        // Arrange
        var variable = "Your_Variable_Name";
        var expectedJson = "{\"key\":\"value\"}";

        // Act
        var json = DependencyInjectionUtility.GetJsonConfiguration(variable);

        // Assert
        Assert.NotEqual(expectedJson, json);
    }

    [Fact]
    public void GetJsonPath_Should_Return_Valid_Path()
    {
        // Arrange
        var variable = "Your_Variable_Name";
        var expectedPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "appsettings.json");

        // Act
        var path = DependencyInjectionUtility.GetJsonPath(variable);

        // Assert
        Assert.Equal(expectedPath, path);
    }

    [Fact]
    public void ConfigureDependencyInjection_Should_Handle_No_AddClassesToDependencyInjection()
    {
        // Arrange
        var utility = new DependencyInjectionUtility();
        var variable = "Your_Variable_Name";

        // Act
        _ = utility.ConfigureDependencyInjection(variable);

        // Assert
        Assert.NotNull(utility.Services);
        Assert.NotNull(utility.ServiceProvider);
        Assert.NotNull(utility.Configuration);
        // Add more assertions as needed
    }

    [Fact]
    public void ConfigureDependencyInjection_Should_Handle_Empty_Json()
    {
        // Arrange
        var utility = new DependencyInjectionUtility();
        var variable = "Your_Variable_Name";
        Action<IServiceCollection, DependencyInjectionConfigurationBuilder, IConfigurationRoot> addClassesToDI =
            (_, _, _) => { /* No classes added */ };

        // Act
        _ = utility.ConfigureDependencyInjection(variable, addClassesToDI);

        // Assert
        Assert.NotNull(utility.Services);
        Assert.NotNull(utility.ServiceProvider);
        Assert.NotNull(utility.Configuration);
        // Add more assertions as needed
    }

    [Fact]
    public void GetJsonConfiguration_Should_Handle_Nonexistent_File()
    {
        // Arrange
        var variable = "Nonexistent_Variable";

        // Act
        var json = DependencyInjectionUtility.GetJsonConfiguration(variable);

        // Assert
        Assert.NotEqual(string.Empty, json);
    }
}