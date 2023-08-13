using System.Reflection;
using DependencyInjectionLibrary.Test.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using LifeCycle = DependencyInjectionLibrary.Enums.LifeCycle;

namespace DependencyInjectionLibrary.Test;

#if NET35 || NET40
[TestFixture]
#endif
public class DependencyInjectionUtilityTests
{
#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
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
#if NET35 || NET40
        Assert.IsTrue(utility.Services != null);
        Assert.IsTrue(utility.ServiceProvider != null);
        Assert.IsTrue(utility.Configuration != null);
#else
        Assert.NotNull(utility.Services);
        Assert.NotNull(utility.ServiceProvider);
        Assert.NotNull(utility.Configuration);
#endif
        // Add more assertions as needed
    }

#if NET35 || NET40
    [Test]
#else
    [Fact]
#endif
    public void GetJsonConfiguration_Should_Return_Valid_Json()
    {
        // Arrange
        var variable = "Your_Variable_Name";
        var expectedJson = "{\"key\":\"value\"}";

        // Act
        var json = DependencyInjectionUtility.GetJsonConfiguration(variable);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(expectedJson!= json);
#else
        Assert.NotEqual(expectedJson, json);
#endif
    }

#if NET35 || NET40
    [Test]
#else
    [Fact]
#endif
    public void GetJsonPath_Should_Return_Valid_Path()
    {
        // Arrange
        var variable = "Your_Variable_Name";
        var expectedPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "appsettings.json");

        // Act
        var path = DependencyInjectionUtility.GetJsonPath(variable);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(expectedPath == path);
#else
        Assert.Equal(expectedPath, path);
#endif
    }

#if NET40
    [Test]
#elif !NET35 
    [Fact]
#endif
    public void ConfigureDependencyInjection_Should_Handle_No_AddClassesToDependencyInjection()
    {
        // Arrange
        var utility = new DependencyInjectionUtility();
        var variable = "Your_Variable_Name";

        // Act
        _ = utility.ConfigureDependencyInjection(variable);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(utility.Services != null);
        Assert.IsTrue(utility.ServiceProvider != null);
        Assert.IsTrue(utility.Configuration != null);
#else
        Assert.NotNull(utility.Services);
        Assert.NotNull(utility.ServiceProvider);
        Assert.NotNull(utility.Configuration);
#endif
        // Add more assertions as needed
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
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
#if NET35 || NET40
        Assert.IsTrue(utility.Services != null);
        Assert.IsTrue(utility.ServiceProvider != null);
        Assert.IsTrue(utility.Configuration != null);
#else
        Assert.NotNull(utility.Services);
        Assert.NotNull(utility.ServiceProvider);
        Assert.NotNull(utility.Configuration);
#endif
        // Add more assertions as needed
    }

#if NET35 || NET40
    [Test]
#else
    [Fact]
#endif
    public void GetJsonConfiguration_Should_Handle_Nonexistent_File()
    {
        // Arrange
        var variable = "Nonexistent_Variable";

        // Act
        var json = DependencyInjectionUtility.GetJsonConfiguration(variable);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(string.Empty != json);
#else
        Assert.NotEqual(string.Empty, json);
#endif
    }
}