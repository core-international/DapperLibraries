using System.Data;
using Microsoft.Extensions.Logging;
using NSubstitute;
using SpreadsheetLibrary.Data;
using Assert = NUnit.Framework.Assert;

namespace SpreedsheetLibrary.Tests;

#if NET35 || NET40
[TestFixture]
#endif
public class NpoiTests
{
    private const string Out = "Out";
    private const string OutTable = "OutTable";
    [SetUp]
    public void Setup()
    {
        if (File.Exists($"{Out}.xlsx"))
        {
            File.Delete($"{Out}.xlsx");
        }

        if (File.Exists($"{OutTable}.xlsx"))
        {
            File.Delete($"{OutTable}.xlsx");
        }
    }

    [Test]
    public void WhenADatasetHasToBeSaved_ExcelFileIsProduced()
    {
        var ds = new DataSet();
        ds.Tables.Add(new DataTable("Test1"));
        ds.Tables[0].Columns.Add("Test11");
        ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());

        ds.Tables.Add(new DataTable("Test2"));
        ds.Tables[1].Columns.Add("Test21");
        ds.Tables[1].Columns.Add("Test22");
        var dataRow = ds.Tables[1].NewRow();
        dataRow[0] = "A";
        dataRow[1] = "B";
        ds.Tables[1].Rows.Add(dataRow);

        ds.ToExcel($"{Out}.xlsx", true, Substitute.For<ILogger>());
        Assert.IsTrue(File.Exists($"{Out}.xlsx"));
    }

#if NET35 || NET40
    [Test]
#else
    [Test]
#endif
    public void WhenADataTableHasToBeSaved_ExcelFileIsProduced()
    {
        var dataTable = new DataTable("Test2");
        dataTable.Columns.Add("Test21");
        dataTable.Columns.Add("Test22");
        var dataRow = dataTable.NewRow();
        dataRow[0] = "A";
        dataRow[1] = "B";
        dataTable.Rows.Add(dataRow);

        dataTable.ToExcel($"{OutTable}.xlsx", true, Substitute.For<ILogger>());
        Assert.IsTrue(File.Exists($"{OutTable}.xlsx"));
    }
}