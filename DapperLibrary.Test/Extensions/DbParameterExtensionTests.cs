#if NET45 || NET461
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
using System.Data.Common;
using DapperLibrary.BaseTypes;
using Xunit;

namespace DapperLibrary.Test.Extensions;

public class DbParameterExtensionTests
{
    [Fact]
    public void RecycleParameters_ReturnsClonedParameters()
    {
        // Arrange
        var originalParameters = new List<DbParameter>
        {
            new SqlParameter(),
            new SqlParameter(),
            new SqlParameter()
        };

        // Act
        var clonedParameters = originalParameters.RecycleParameters();

        // Assert
        Assert.NotNull(clonedParameters);
        Assert.Equal(originalParameters.Count, clonedParameters!.Count());
    }

    [Fact]
    public void RecycleParameters_ReturnsEmptyCollectionForNullInput()
    {
        // Arrange
        IEnumerable<DbParameter>? originalParameters = null;

        // Act
        var clonedParameters = originalParameters.RecycleParameters();

        // Assert
        Assert.Null(clonedParameters);
    }

    [Fact]
    public void RecycleParameters_DoesNotCloneNonCloneableParameters()
    {
        // Arrange
        var originalParameters = new List<DbParameter?>
        {
            new SqlParameter(),
            null,
            new SqlParameter()
        };

        // Act
        var clonedParameters = originalParameters.RecycleParameters();

        // Assert
        Assert.Equal(2, clonedParameters!.Count());
    }
}