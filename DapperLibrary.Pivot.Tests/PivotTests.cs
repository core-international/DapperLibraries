using DapperLibrary.Test.Helpers;
using Xunit;

namespace DapperLibrary.Pivot.Tests;

[Collection("Non-Parallel Collection")]
public class PivotTests
{
    [Fact]
    public void TestPivot()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetDataTableFromXml();

        // Act
        var pivot = dataTable.Pivot(new[] { "Operatore" }, "SettoreTipoServizio",
            "DescrizioneServizio", "SoggettoFavore", "SoggettoContro", "PaganteFattura", "Telaio", "Targa", "Data");
        
        // Assert
        Assert.True(pivot!.Rows.Count > 0);
        Assert.True(pivot.Rows.Count < dataTable!.Rows.Count);
    }

    [Fact]
    public void TestPivotWithCount()
    {
        // Arrange
        var dataTable = TestDataTableHelper.GetDataTableFromXml();

        // Act
        var pivot = dataTable.Pivot("SettoreTipoServizio",
            "DescrizioneServizio", "SoggettoFavore", "SoggettoContro", "PaganteFattura", "Telaio", "Targa", "Data");
        
        // Assert
        Assert.True(pivot!.Rows.Count > 0);
        Assert.True(pivot.Rows.Count < dataTable!.Rows.Count);
    }
}