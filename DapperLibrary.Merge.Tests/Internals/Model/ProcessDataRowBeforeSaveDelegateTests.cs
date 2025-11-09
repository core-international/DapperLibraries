using DapperLibrary.Model;
using DataTable = System.Data.DataTable;

namespace DapperLibrary.Merge.Tests.Model;

public class ProcessDataRowBeforeSaveDelegateTests
{
    [Fact]
    public void Delegate_CanBeInvoked()
    {
        ProcessDataRowBeforeSave handler = (row, fieldValues, table, command, index, keys) =>
        {
            return row != null && table != null;
        };

        var table = new DataTable();
        table.Columns.Add("A");
        var row = table.NewRow();

        var result = handler(row, null, "TestTable", DmlCommandType.Insert, 0, null);

        Assert.True(result);
    }
}