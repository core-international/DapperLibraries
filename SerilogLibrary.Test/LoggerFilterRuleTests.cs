using Microsoft.Extensions.Logging;

namespace SerilogLibrary.Test;

public class LoggerFilterRuleTests
{
    [Fact]
    public void Constructor_Should_Set_Properties_Correctly()
    {
        // Arrange
        string providerName = "TestProvider";
        string categoryName = "TestCategory";
        LogLevel logLevel = LogLevel.Information;
        Func<string, string, LogLevel, bool> filter = (_, _, _) => true;

        // Act
        var rule = new LoggerFilterRule(providerName, categoryName, logLevel, filter);

        // Assert
        Assert.Equal(providerName, rule.ProviderName);
        Assert.Equal(categoryName, rule.CategoryName);
        Assert.Equal(logLevel, rule.LogLevel);
        Assert.Equal(filter, rule.Filter);
    }

    [Fact]
    public void ToString_Should_Return_Correct_Format()
    {
        // Arrange
        var rule = new LoggerFilterRule("Provider", "Category", LogLevel.Debug, null);
        var expected = "ProviderName: 'Provider', CategoryName: 'Category', LogLevel: 'Debug', Filter: ''";

        // Act
        var result = rule.ToString();

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Constructor_Should_Set_Properties_When_Filter_Null()
    {
        // Arrange
        string providerName = "TestProvider";
        string categoryName = "TestCategory";
        LogLevel logLevel = LogLevel.Information;

        // Act
        var rule = new LoggerFilterRule(providerName, categoryName, logLevel, null);

        // Assert
        Assert.Equal(providerName, rule.ProviderName);
        Assert.Equal(categoryName, rule.CategoryName);
        Assert.Equal(logLevel, rule.LogLevel);
        Assert.Null(rule.Filter);
    }

    [Fact]
    public void Constructor_Should_Set_Properties_When_All_Null()
    {
        // Arrange
        // All parameters are null

        // Act
        var rule = new LoggerFilterRule(null, null, null, null);

        // Assert
        Assert.Null(rule.ProviderName);
        Assert.Null(rule.CategoryName);
        Assert.Null(rule.LogLevel);
        Assert.Null(rule.Filter);
    }

    [Fact]
    public void ToString_Should_Return_Correct_Format_When_Properties_Null()
    {
        // Arrange
        var rule = new LoggerFilterRule(null, null, null, null);
        var expected = "ProviderName: '', CategoryName: '', LogLevel: '', Filter: ''";

        // Act
        var result = rule.ToString();

        // Assert
        Assert.Equal(expected, result);
    }
}