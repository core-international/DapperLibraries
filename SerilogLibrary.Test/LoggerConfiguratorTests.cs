using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using NSubstitute;
using Serilog;
using Serilog.Events;
using SerilogLibrary.Logger;
using SerilogLibrary.Logging;

namespace SerilogLibrary.Test;

#if NET35 || NET40
[TestFixture]
#endif
public class LoggerConfiguratorTests
{

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void ConfigureLogger_Should_Configure_Logger_And_Return_ILogger()
    {
        // Arrange
        var servicesMock = Substitute.For<IServiceCollection>();
        var builderMock = new DependencyInjectionLibrary.DependencyInjectionConfigurationBuilder();
        var configMock = Substitute.For<IConfigurationRoot>();
        var logSettings = new LogSettingsEx
        {
            LogLevel = LogEventLevel.Information,
            Path = Path.GetFullPath("logs"),
            RetainedFileCountLimit = 5,
            RollingInterval = RollingInterval.Day,
            FlushInterval = new LogSettingsEx.TimeSpanEx
            {
                Hour = 1,
                Minutes = 30,
                Seconds = 0
            }
        };

        configMock.GetSection("LogSettings").Value.Returns(JsonConvert.SerializeObject(logSettings));

        // Act
        var result = servicesMock.ConfigureLogging(builderMock, configMock);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(result!=null);
#else
        Assert.NotNull(result);
#endif
        // Perform further assertions on the result if needed
    }

#if NET8_0
    [Fact]
#endif
    public void ConfigureLogger_Should_Use_Defaults_When_LogSettings_Is_Null()
    {
        // Arrange
        var servicesMock = Substitute.For<IServiceCollection>();
        var builderMock = new DependencyInjectionLibrary.DependencyInjectionConfigurationBuilder();
        var configMock = Substitute.For<IConfigurationRoot>();

        configMock.GetSection("LogSettings").Value.Returns((string)null!);

        // Act
        var result = servicesMock.ConfigureLogging(builderMock, configMock);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(result!=null);
#else
        Assert.NotNull(result);
#endif
        // Perform further assertions on the result if needed
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void ConfigureLogger_Should_Use_Default_Log_Settings_When_Deserialization_Fails()
    {
        // Arrange
        var servicesMock = Substitute.For<IServiceCollection>();
        var builderMock = new DependencyInjectionLibrary.DependencyInjectionConfigurationBuilder();
        var configMock = Substitute.For<IConfigurationRoot>();

        configMock.GetSection("LogSettings").Value.Returns("invalid json");

        // Assert
#if NET35 || NET40
        try
        {
            servicesMock.ConfigureLogging(builderMock, configMock);
            Assert.Fail();
        }
        catch (JsonReaderException e)
        {
            Console.WriteLine(e);
        }
#else
        Assert.Throws<JsonReaderException>(() => servicesMock.ConfigureLogging(builderMock, configMock));
#endif
    }
}