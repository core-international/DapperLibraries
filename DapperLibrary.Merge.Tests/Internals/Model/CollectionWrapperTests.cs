using System.Collections;
using DapperLibrary.Model;

namespace DapperLibrary.Merge.Tests.Model;

public class CollectionWrapperTests
{
    [Fact]
    public void Create_NullEnumerable_ReturnsNull()
    {
        var wrapper = CollectionWrapper<int>.Create(null);
        Assert.Null(wrapper);
    }

    [Fact]
    public void Create_ValidEnumerable_ReturnsWrapper()
    {
        var source = new[] { 1, 2, 3 };
        var wrapper = CollectionWrapper<int>.Create(source);

        Assert.NotNull(wrapper);
        Assert.Equal(3, wrapper.Count);
    }

    [Fact]
    public void Count_ReturnsCorrectValue()
    {
        var wrapper = CollectionWrapper<int>.Create(new List<int> { 10, 20, 30 })!;
        Assert.Equal(3, wrapper.Count);
    }

    [Fact]
    public void Indexer_Get_ReturnsCorrectElement()
    {
        var wrapper = CollectionWrapper<int>.Create(new[] { 5, 6, 7 })!;
        Assert.Equal(6, wrapper[1]);
    }

    [Fact]
    public void Indexer_Set_UpdatesElement()
    {
        var wrapper = CollectionWrapper<int>.Create(new[] { 10, 20, 30 })!;
        wrapper[1] = 99;

        Assert.Equal(99, wrapper[1]);
    }

    [Fact]
    public void EnsureList_CachesListInstance()
    {
        var wrapper = CollectionWrapper<int>.Create(new[] { 1, 2, 3 })!;
        var list1 = wrapper.EnsureList();
        var list2 = wrapper.EnsureList();

        Assert.Same(list1, list2);
    }

    [Fact]
    public void ToString_UsesFormatAsJson()
    {
        var wrapper = CollectionWrapper<int>.Create(new[] { 1, 2, 3 })!;
        var result = wrapper.ToString();

        Assert.Equal("[\r\n  1,\r\n  2,\r\n  3\r\n]", result);
    }

    [Fact]
    public void WorksWithNonGenericIEnumerable()
    {
        IEnumerable source = new ArrayList { 1, 2, 3 };
        var wrapper = CollectionWrapper<int>.Create(source);

        Assert.Equal(3, wrapper!.Count);
        Assert.Equal(2, wrapper[1]);
    }
}