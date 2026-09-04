using DapperLibrary.Model;

namespace DapperLibrary.Merge.Tests.Model;

public class CollectionByNameTests
{
    [Fact]
    public void Create_NullEnumerable_ReturnsNull()
    {
        var wrapper = CollectionByName<int>.Create(
            null,
            o => o.ToString()!,
            o => (int)o
        );

        Assert.Null(wrapper);
    }

    [Fact]
    public void Create_ValidEnumerable_ReturnsWrapper()
    {
        var data = new[] { new { Key = "A", Value = 1 } };

        var wrapper = CollectionByName<int>.Create(
            data,
            o => ((dynamic)o).Key,
            o => (int)((dynamic)o).Value
        );

        Assert.NotNull(wrapper);
    }

    [Fact]
    public void Count_UsesDictionaryCount_AfterDictionaryIsCreated()
    {
        var data = new[] { new { K = "A", V = 1 }, new { K = "B", V = 2 } };

        var wrapper = CollectionByName<int>.Create(
            data,
            o => ((dynamic)o).K,
            o => (int)((dynamic)o).V
        )!;

        // Force creation
        _ = wrapper["A"];

        Assert.Equal(2, wrapper.Count);
    }

    [Fact]
    public void Indexer_Get_ReturnsCorrectElement()
    {
        var data = new[] { new { K = "A", V = 123 } };

        var wrapper = CollectionByName<int>.Create(
            data,
            o => ((dynamic)o).K,
            o => (int)((dynamic)o).V
        )!;

        Assert.Equal(123, wrapper["A"]);
    }

    [Fact]
    public void Indexer_Set_UpdatesElement()
    {
        var data = new[] { new { K = "A", V = 10 } };

        var wrapper = CollectionByName<int>.Create(
            data,
            o => ((dynamic)o).K,
            o => (int)((dynamic)o).V
        )!;

        wrapper["A"] = 999;

        Assert.Equal(999, wrapper["A"]);
    }

    [Fact]
    public void EnsureDictionary_CachesDictionaryInstance()
    {
        var data = new[] { new { K = "X", V = 1 } };

        var wrapper = CollectionByName<int>.Create(
            data,
            o => ((dynamic)o).K,
            o => (int)((dynamic)o).V
        )!;

        var d1 = wrapper.EnsureDictionary();
        var d2 = wrapper.EnsureDictionary();

        Assert.Same(d1, d2);
    }

    [Fact]
    public void ToString_UsesFormatAsJson()
    {
        var data = new[] { new { K = "A", V = 1 }, new { K = "B", V = 2 } };

        var wrapper = CollectionByName<int>.Create(
            data,
            o => ((dynamic)o).K,
            o => (int)((dynamic)o).V
        )!;

        var result = wrapper.ToString();

        Assert.Equal("{\r\n  \"A\": 1,\r\n  \"B\": 2\r\n}", result.Replace(", ", ","));
    }

}