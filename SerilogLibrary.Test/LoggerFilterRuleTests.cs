using Microsoft.Extensions.Logging;

namespace SerilogLibrary.Test;

#if NET35 || NET40
[TestFixture]
#endif
public class LoggerFilterRuleTests
{
#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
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
#if NET35 || NET40
        Assert.IsTrue(providerName == rule.ProviderName);
        Assert.IsTrue(categoryName == rule.CategoryName);
        Assert.IsTrue(logLevel == rule.LogLevel);
        Assert.IsTrue(filter == rule.Filter);
#else
        Assert.Equal(providerName, rule.ProviderName);
        Assert.Equal(categoryName, rule.CategoryName);
        Assert.Equal(logLevel, rule.LogLevel);
        Assert.Equal(filter, rule.Filter);
#endif
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void ToString_Should_Return_Correct_Format()
    {
        // Arrange
        var rule = new LoggerFilterRule("Provider", "Category", LogLevel.Debug, null);
        var expected = "ProviderName: 'Provider', CategoryName: 'Category', LogLevel: 'Debug', Filter: ''";

        // Act
        var result = rule.ToString();

        // Assert
#if NET35 || NET40
        Assert.IsTrue(expected == result);
#else
        Assert.Equal(expected, result);
#endif
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Constructor_Should_Set_Properties_When_Filter_Null()
    {
        // Arrange
        string providerName = "TestProvider";
        string categoryName = "TestCategory";
        LogLevel logLevel = LogLevel.Information;

        // Act
        var rule = new LoggerFilterRule(providerName, categoryName, logLevel, null);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(providerName == rule.ProviderName);
        Assert.IsTrue(categoryName == rule.CategoryName);
        Assert.IsTrue(logLevel == rule.LogLevel);
        Assert.IsTrue(rule.Filter == null);
#else
        Assert.Equal(providerName, rule.ProviderName);
        Assert.Equal(categoryName, rule.CategoryName);
        Assert.Equal(logLevel, rule.LogLevel);
        Assert.Null(rule.Filter);
#endif
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Constructor_Should_Set_Properties_When_All_Null()
    {
        // Arrange
        // All parameters are null

        // Act
        var rule = new LoggerFilterRule(null, null, null, null);

        // Assert
#if NET35 || NET40
        Assert.IsTrue(null == rule.ProviderName);
        Assert.IsTrue(null == rule.CategoryName);
        Assert.IsTrue(null == rule.LogLevel);
        Assert.IsTrue(null == rule.Filter);
#else
        Assert.Null(rule.ProviderName);
        Assert.Null(rule.CategoryName);
        Assert.Null(rule.LogLevel);
        Assert.Null(rule.Filter);
#endif
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void ToString_Should_Return_Correct_Format_When_Properties_Null()
    {
        // Arrange
        var rule = new LoggerFilterRule(null, null, null, null);
        var expected = "ProviderName: '', CategoryName: '', LogLevel: '', Filter: ''";

        // Act
        var result = rule.ToString();

        // Assert
#if NET35 || NET40
        Assert.IsTrue(expected == result);
#else
        Assert.Equal(expected, result);
#endif
    }
}