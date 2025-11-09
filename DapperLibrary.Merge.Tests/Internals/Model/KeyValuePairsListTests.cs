using DapperLibrary.Model;

namespace DapperLibrary.Merge.Tests.Model;

public class KeyValuePairsListTests
{
    [Fact]
    public void Constructor_NormalizesToLowercase()
    {
        var list = new KeyValuePairs.List("Flag=True");

        Assert.True(list.GetBoolean("flag"));
    }

    [Fact]
    public void Constructor_RemovesSpacesAroundEquals()
    {
        var list = new KeyValuePairs.List("enabled = true; disabled= false ; test =false");

        Assert.True(list.GetBoolean("enabled"));
        Assert.False(list.GetBoolean("disabled"));
        Assert.False(list.GetBoolean("test"));
    }

    [Fact]
    public void GetBoolean_ReturnsTrue_WhenKeyEqualsTrue()
    {
        var list = new KeyValuePairs.List("option=true");

        Assert.True(list.GetBoolean("option"));
    }

    [Fact]
    public void GetBoolean_ReturnsFalse_WhenKeyEqualsFalse()
    {
        var list = new KeyValuePairs.List("enabled=false");

        Assert.False(list.GetBoolean("enabled"));
    }

    [Fact]
    public void GetBoolean_ReturnsDefault_WhenKeyNotPresent()
    {
        var list = new KeyValuePairs.List("a=true;b=false");

        Assert.True(list.GetBoolean("missing", defaultValue: true));
        Assert.False(list.GetBoolean("missing", defaultValue: false));
    }

    [Fact]
    public void GetBoolean_ReturnsFalse_WhenKeyNotPresent_AndNoDefaultGiven()
    {
        var list = new KeyValuePairs.List("x=true");

        Assert.False(list.GetBoolean("y"));
    }

    [Fact]
    public void GetBoolean_DoesNotTrigger_OnPartialMatch()
    {
        var list = new KeyValuePairs.List("abc=true");

        Assert.False(list.GetBoolean("a"));     // should not match substring
        Assert.False(list.GetBoolean("ab"));    // should not match substring
        Assert.True(list.GetBoolean("abc"));    // correct key
    }

    [Fact]
    public void AcceptsNullInConstructor()
    {
        var list = new KeyValuePairs.List(null);

        Assert.False(list.GetBoolean("anything"));
    }

    [Fact]
    public void Constructor_CleansAllRepeatedPatterns()
    {
        var list = new KeyValuePairs.List("a = true b = false c  =  true");

        Assert.True(list.GetBoolean("a"));
        Assert.False(list.GetBoolean("b"));
        Assert.True(list.GetBoolean("c"));
    }

    [Fact]
    public void GetBoolean_HandlesMultipleEntries()
    {
        var list = new KeyValuePairs.List("x=true;y=false;z=true");

        Assert.True(list.GetBoolean("x"));
        Assert.False(list.GetBoolean("y"));
        Assert.True(list.GetBoolean("z"));
    }
}