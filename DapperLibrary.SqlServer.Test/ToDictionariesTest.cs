using System.Linq;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.SqlServer.Test.Helpers;
using NUnit.Framework;

namespace DapperLibrary.SqlServer.Test;

public class ToDictionariesTest
{

    [Test]
    public void DataTableToDictionariesTest()
    {
        var dataTable = DataTableGetterHelper.GetDataTable();
        var safeDictionaries = dataTable.ToDictionaries().ToArray();

        Assert.That(safeDictionaries.Length, Is.EqualTo(dataTable.Rows.Count));
    }

    [Test]
    public void DataReaderToDictionariesTest()
    {
        var dataTable = DataTableGetterHelper.GetDataTable();
        var dataReader = dataTable.ToDataReader();
        var safeDictionaries = dataReader.ToDictionaries().ToArray();

        Assert.That(safeDictionaries.Length, Is.EqualTo(dataTable.Rows.Count));
    }
}