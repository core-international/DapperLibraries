using System.Data;
using SpreadsheetLibrary.Data;

namespace SerilogLibrary.Test;

#if NET35 || NET40
[TestFixture]
#endif
public class ShowTableAsExcelTests
{
#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void ShowTableAsExcel_Should_OpenExcel()
    {
        var dataTable = new DataTable();
        dataTable.TableName= Guid.NewGuid().ToString().Substring(0,30);
        dataTable.Columns.Add(new DataColumn("TestColumn", typeof(string)));
        dataTable.Rows.Add(dataTable.NewRow());
        dataTable.Rows[0][0] = "TestData";
        var process=dataTable.ShowTableAsExcel();
#if NET35 || NET40
        Assert.IsNotNull(process);
#else
        Assert.NotNull(process);
#endif
    }
}