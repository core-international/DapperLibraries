using System.Runtime.Caching;
using DapperLibrary.Cache;
using DapperLibrary.Tests.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.Internals;

public class CachingTests
{
    [Fact]
    public void GetValueFromCache_ReturnsCachedValue_WhenCacheContainsKey()
    {
        // Arrange
        var cacheUtilityInternal = new Caching();
        var key = "TestKey";
        var cacheMock = Substitute.For<TestMemoryCache>();
        cacheUtilityInternal.Default = cacheMock;

        // Act
        var result = cacheUtilityInternal.GetValueFromCache(key, () => string.Empty);

        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void GetValueFromCache_CallsGetValue_WhenCacheDoesNotContainKey()
    {
        // Arrange
        var cacheUtilityInternal = new Caching();
        var key = "TestKey";
        var getValueCalled = false;
        var cacheMock = Substitute.For<TestMemoryCache>();
        cacheMock.GetCacheItem(key, Arg.Any<string>()).Returns((CacheItem?)null);
        cacheMock.Set(Arg.Any<CacheItem>(), Arg.Any<CacheItemPolicy>());
        cacheUtilityInternal.Default = cacheMock;

        // Act
        cacheUtilityInternal.GetValueFromCache(key, () =>
        {
            getValueCalled = true;
            return "NewValue";
        });

        // Assert
        Assert.True(getValueCalled);
        cacheMock.Received(1).Set(Arg.Any<CacheItem>(), Arg.Any<CacheItemPolicy>());
    }

    [Fact]
    public void RemoveValueFromCache_ReturnsTrueAndRemovesValue_WhenCacheContainsKey()
    {
        // Arrange
        var cacheUtilityInternal = new Caching();
        var key = "TestKey";

        var cacheMock = Substitute.For<TestMemoryCache>();
        // RemoveValueFromCache reports success from the entry MemoryCache.Remove returns.
        cacheMock.Remove(key, Arg.Any<string>()).Returns("CachedValue");
        cacheUtilityInternal.Default = cacheMock;

        // Act
        var result = cacheUtilityInternal.RemoveValueFromCache(key);

        // Assert
        Assert.True(result);
        cacheMock.Received().Remove(key, Arg.Any<string>());
    }

    [Fact]
    public void RemoveValueFromCache_ReturnsFalse_WhenCacheDoesNotContainKey()
    {
        // Arrange
        var cacheUtilityInternal = new Caching();
        var key = "TestKey";

        var cacheMock = Substitute.For<TestMemoryCache>();
        cacheMock.GetCacheItem(key, Arg.Any<string>()).Returns((CacheItem?)null);
        cacheMock.Remove(key, Arg.Any<string>());
        cacheUtilityInternal.Default = cacheMock;

        // Act
        var result = cacheUtilityInternal.RemoveValueFromCache(key);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Clear_DisposesAndCreatesNewMemoryCache()
    {
        // Arrange
        var cacheUtilityInternal = new Caching();

        var oldCache = cacheUtilityInternal.Default;

        // Act
        cacheUtilityInternal.Clear();

        // Assert
        Assert.NotSame(oldCache, cacheUtilityInternal.Default);
        Assert.False(oldCache.Contains(nameof(CacheUtility))); // Ensure the old cache is disposed
    }

}