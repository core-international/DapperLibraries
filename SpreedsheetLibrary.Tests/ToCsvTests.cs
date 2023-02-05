using System.Data;
using System.Globalization;
using DapperLibrary.Extensions.Data.Manipulation;
using SpreadsheetLibrary.Csv;
using SpreadsheetLibrary.Extensions.Csv;
using SpreadsheetLibrary.Extensions.Data;

namespace SpreedsheetLibrary.Tests;

public class ToCsvTests
{
    [Test]
    public void WhenADataTableHasToBeSavedToCsv_CsvFileIsProduced()
    {
        var table = new DataTable("Test");
        table.Columns.Add("Column\n1", typeof(string));
        table.Columns.Add("Column,2", typeof(string));
        table.Columns.Add("Column\"3", typeof(string));

        var dataRow = table.NewRow();
        dataRow["Column\n1"] = $"a{CultureInfo.InvariantCulture.TextInfo.ListSeparator}b";
        dataRow["Column,2"] = "a\nb";
        dataRow["Column\"3"] = "ab\"";
        table.Rows.Add(dataRow);
        dataRow = table.NewRow();
        dataRow["Column\n1"] = $"\"a{CultureInfo.InvariantCulture.TextInfo.ListSeparator}b";
        dataRow["Column,2"] = "a\"b";
        dataRow["Column\"3"] = "c";
        table.Rows.Add(dataRow);
        var csv = table.ToCsv(CultureInfo.InvariantCulture);

        var dataTable = CsvHandler.ToDataTable(CultureInfo.InvariantCulture,csv);
        Assert.DoesNotThrow(() => dataTable.IsEquivalent(table));
    }
}