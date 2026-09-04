using DapperLibrary.Base;

namespace DapperLibrary.Merge.Tests.Base;

public class SqlFormatterTests
{
    [Fact]
    public void Format_SimpleSelect_ReturnsSuccess()
    {
        var formatter = new SqlFormatter();
        var sql = "SELECT Id, Name FROM Users";

        var result = formatter.Format(sql);

        Assert.True(formatter.Success);
        Assert.NotNull(result);
        Assert.Contains("select", result.ToLower());
        Assert.Contains("from", result.ToLower());
        Assert.Equal(result, formatter.LastResult);
    }

    [Fact]
    public void Format_WithSingleLineComment_RemovesComment_WhenOptionTrue()
    {
        var formatter = new SqlFormatter();
        var sql = "SELECT Id --comment\n FROM Users";
        var options = "RemoveComments=true";

        var result = formatter.Format(sql, options);

        Assert.True(formatter.Success);
        Assert.DoesNotContain("--comment", result);
    }

    [Fact]
    public void Format_WithMultiLineComment_RemovesComment_WhenOptionTrue()
    {
        var formatter = new SqlFormatter();
        var sql = "SELECT Id /* comment */ FROM Users";
        var options = "RemoveComments=true";

        var result = formatter.Format(sql, options);

        Assert.True(formatter.Success);
        Assert.DoesNotContain("/* comment */", result);
    }

    [Fact]
    public void Format_UnbalancedParentheses_Fails()
    {
        var formatter = new SqlFormatter();
        var sql = "SELECT (Id, Name FROM Users"; // missing closing )

        var result = formatter.Format(sql);

        Assert.False(formatter.Success);
        Assert.StartsWith("/*\r\nFormatting terminated on error", result);
    }

    [Fact]
    public void Format_NullInput_ReturnsEmptySelect()
    {
        var formatter = new SqlFormatter();

        var result = formatter.Format(null);

        Assert.True(formatter.Success);
        Assert.NotNull(result);
        Assert.Equal(result, formatter.LastResult);
    }

    [Fact]
    public void Format_HandlesCaseStatements()
    {
        var formatter = new SqlFormatter();
        var sql = "SELECT CASE WHEN Id>0 THEN 'Yes' ELSE 'No' END AS Status FROM Users";

        var result = formatter.Format(sql);

        Assert.True(formatter.Success);
        Assert.Contains("case", result!.ToLower());
        Assert.Contains("when", result.ToLower());
        Assert.Contains("then", result.ToLower());
        Assert.Contains("end", result.ToLower());
    }
}