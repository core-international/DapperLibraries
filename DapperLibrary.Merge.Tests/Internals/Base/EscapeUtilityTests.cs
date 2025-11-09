using DapperLibrary.Base;

namespace DapperLibrary.Merge.Tests.Base;

public class EscapeUtilityTests
{
    [Theory]
    [InlineData("param", "{param}")]
    [InlineData("", "{}")]
    [InlineData(null, "{}")]
    public void Escape_WrapsParameterInBraces(string input, string expected)
    {
        var result = EscapeUtility.Escape(input);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ReplaceParameterInCommandText_ReplacesSingleOccurrence_WhenSearchAllFalse()
    {
        var commandText = "SELECT * FROM Table WHERE Col=@p1 AND Col2=@p1";
        var parameter = "@p1";
        var targetName = "@param";

        var result = EscapeUtility.ReplaceParameterInCommandText(commandText, parameter, targetName, false);

        Assert.Equal("SELECT * FROM Table WHERE Col=@param AND Col2=@p1", result);
    }

    [Fact]
    public void ReplaceParameterInCommandText_ReplacesAllOccurrences_WhenSearchAllTrue()
    {
        var commandText = "SELECT * FROM Table WHERE Col=@p1 AND Col2=@p1";
        var parameter = "@p1";
        var targetName = "@param";

        var result = EscapeUtility.ReplaceParameterInCommandText(commandText, parameter, targetName, true);

        Assert.Equal("SELECT * FROM Table WHERE Col=@param AND Col2=@param", result);
    }

    [Fact]
    public void ReplaceParameterInCommandText_HandlesEmptyString()
    {
        var result = EscapeUtility.ReplaceParameterInCommandText("", "@p", "@param", true);
        Assert.Equal("", result);
    }
}