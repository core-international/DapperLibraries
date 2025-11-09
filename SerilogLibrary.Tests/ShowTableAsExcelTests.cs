using System.Data;
using System.Diagnostics;
using NSubstitute;
using SpreadsheetLibrary;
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
        DataTableExtension.Process = Substitute.For<IProcess>();
        DataTableExtension.Process.Start(Arg.Any<ProcessStartInfo>()).Returns(Substitute.For<Process>());
        var process=DataTableExtension.ShowTableAsExcel(dataTable, p =>
        {
            Thread.Sleep(500);
        });
        Assert.NotNull(process);
    }
}