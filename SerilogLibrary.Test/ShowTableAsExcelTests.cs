using System.Data;
using SpreadsheetLibrary.Data;

namespace SerilogLibrary.Test;

public class ShowTableAsExcelTests
{
    [Fact]
    public void ShowTableAsExcel_Should_OpenExcel()
    {
        var dataTable = new DataTable();
        dataTable.TableName= Guid.NewGuid().ToString().Substring(0,30);
        dataTable.Columns.Add(new DataColumn("TestColumn", typeof(string)));
        dataTable.Rows.Add(dataTable.NewRow());
        dataTable.Rows[0][0] = "TestData";
        var process=dataTable.ShowTableAsExcel();
        Assert.NotNull(process);
    }
}