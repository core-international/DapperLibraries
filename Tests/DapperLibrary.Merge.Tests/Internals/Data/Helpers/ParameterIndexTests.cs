using DapperLibrary.Data.Helpers;

namespace DapperLibrary.Merge.Tests.Data.Helpers;

public class ParameterIndexTests
{
    [Fact]
    public void GetFromCommandText_ReturnsMinusOne_WhenParameterIsNull()
    {
        // Act
        var result = ParameterIndex.GetFromCommandText("SELECT * FROM X", null);

        // Assert
        Assert.Equal(-1, result);
    }

    [Fact]
    public void GetFromCommandText_FindsParameter_WhenPresent()
    {
        // Arrange
        var sql = "SELECT * FROM Users WHERE Id = @Id";

        // Act
        var result = ParameterIndex.GetFromCommandText(sql, "@Id");

        // Assert
        Assert.Equal(sql.IndexOf("@Id", StringComparison.Ordinal), result);
    }

    [Fact]
    public void GetFromCommandText_ReturnsMinusOne_WhenCommandTextIsNull()
    {
        // Act
        var result = ParameterIndex.GetFromCommandText(null, "@Id");

        // Assert
        Assert.Equal(-1, result);
    }

    [Fact]
    public void GetFromCommandText_IgnoresEscapedParameter()
    {
        // Arrange  
        // EscapeUtility.Escape("@Id") ==> "{@Id}"
        var sql = "SELECT * FROM X WHERE Name = '{@Id}' AND Id = @Id";

        // Act  
        var result = ParameterIndex.GetFromCommandText(sql, "@Id");

        // Assert  
        // Must skip the escaped "\@Id" and match the real one
        var lastIndexOf = sql.LastIndexOf("@Id", StringComparison.Ordinal);
        Assert.Equal(lastIndexOf, result);
    }

    [Fact]
    public void GetFromCommandText_SkipsMultipleEscapedParameters()
    {
        // Arrange
        var sql = "Value1='{@Id}', Value2='{@Id}', Real=@Id";

        // Act
        var result = ParameterIndex.GetFromCommandText(sql, "@Id");

        // Assert
        var lastIndexOf = sql.LastIndexOf("@Id", StringComparison.Ordinal);
        Assert.Equal(lastIndexOf, result);
    }

    [Fact]
    public void GetFromCommandText_ReturnsMinusOne_WhenNotFound()
    {
        // Arrange
        var sql = "SELECT * FROM Table WHERE Name = 'ABC'";

        // Act
        var result = ParameterIndex.GetFromCommandText(sql, "@Id");

        // Assert
        Assert.Equal(-1, result);
    }

    [Fact]
    public void GetFromCommandText_HandlesParameterLongerThanText()
    {
        // Arrange
        var sql = "ABC";
        var parameter = "ABCDEFG";

        // Act
        var result = ParameterIndex.GetFromCommandText(sql, parameter);

        // Assert
        Assert.Equal(-1, result);
    }

    [Fact]
    public void GetFromCommandText_MultipleRealMatches_ReturnsFirstNonEscaped()
    {
        // Arrange
        var sql = "Start @Id middle \\@Id end @Id";

        // Act
        var result = ParameterIndex.GetFromCommandText(sql, "@Id");

        // Assert
        var expected = sql.IndexOf("@Id", StringComparison.Ordinal);
        Assert.Equal(expected, result);
    }
}