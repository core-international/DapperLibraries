using System.Text;
using DapperLibrary.Base;

namespace DapperLibrary.Merge.Tests.Base;

public class StringUtilityTests
{
    [Fact]
    public void Left_ReturnsCorrectSubstring()
    {
        var s = "abcdef";
        Assert.Equal("abc", s.Left(3));
        Assert.Equal("abcd", s.Left(4));
        Assert.Equal("", s.Left(0));
        Assert.Equal("abcd", s.Left(-2)); // -2 means length-2 = 4
    }

    [Fact]
    public void Right_ReturnsCorrectSubstring()
    {
        var s = "abcdef";
        Assert.Equal("def", s.Right(3));
        Assert.Equal("ef", s.Right(2));
        Assert.Equal("", s.Right(0));
        var actual = s.Right(-2);
        Assert.Equal("cdef", actual); // negative means take length + (-2) = 4
    }

    [Fact]
    public void Mid_ReturnsCorrectSubstring()
    {
        var s = "abcdef";
        Assert.Equal("cd", s.Mid(2, 4));
        Assert.Equal("ef", s.Mid(4, 6));
        Assert.Equal("", s.Mid(3, 3));
        Assert.Null(s.Mid(5, 3)); // start > end
    }

    [Fact]
    public void GreaterThan_WorksCorrectly()
    {
        var s = "abc";
        Assert.True(s.GreaterThan("a"));
        Assert.False(s.GreaterThan("z"));
        var sb = new StringBuilder("abc");
        Assert.True(sb.GreaterThan("a"));
    }

    [Fact]
    public void In_ChecksMembership()
    {
        var s = "abc";
        Assert.True(s.In(new[] { "abc", "def" }));
        Assert.False(s.In(new[] { "def", "ghi" }));
        Assert.True(s.In("abcdef"));
    }

    [Fact]
    public void Repeat_RepeatsString()
    {
        var s = "ab";
        Assert.Equal("ababab", s.Repeat(3));
        Assert.Equal("", "".Repeat(5));
    }

    [Fact]
    public void Ellipses_TruncatesCorrectly()
    {
        var s = "abcdefghijklmnopqrstuvwxyz";
        var ellipses = s.Ellipses(10, 5);
        Assert.Equal("ab...vwxyz", ellipses);
        ellipses = s.Ellipses(4, 0);
        Assert.Equal("a...", ellipses);
        ellipses = "abc".Ellipses(10, 0);
        Assert.Equal("abc", ellipses);
    }

    [Fact]
    public void Replace_ReplacesIgnoringCase()
    {
        var s = "AbCabcABC";
        var replace = s.Replace("abc", "XYZ", StringUtility.IgnoreCase);
        Assert.Equal("XYZXYZXYZ", replace);
        replace = s.Replace("abc", "XYZ", StringUtility.UseCase);
        Assert.Equal("AbCXYZABC", replace);
    }

    [Fact]
    public void ToRegEx_ReturnsCorrectOptions()
    {
        Assert.Equal(System.Text.RegularExpressions.RegexOptions.IgnoreCase,
            StringUtility.ToRegEx(StringComparison.CurrentCultureIgnoreCase));
        Assert.Equal(System.Text.RegularExpressions.RegexOptions.None,
            StringUtility.ToRegEx(StringComparison.CurrentCulture));
    }

    [Fact]
    public void GreaterThan_StringBuilder_Works()
    {
        var sb = new StringBuilder("xyz");
        Assert.True(sb.GreaterThan("abc"));
        Assert.False(sb.GreaterThan("zzz"));
    }
}