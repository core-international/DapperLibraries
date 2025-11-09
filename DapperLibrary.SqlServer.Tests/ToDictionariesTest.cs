using System.Data;
using System.Linq;
using DapperLibrary.SqlServer.Tests.Helpers;
using Xunit;

namespace DapperLibrary.SqlServer.Tests;

public class ToDictionariesTest
{

    [Fact]
    public void DataTableToDictionariesTest()
    {
        var dataTable = DataTableGetterHelper.GetDataTable();
        var safeDictionaries = dataTable.ToDictionaries().ToArray();

        Assert.True(safeDictionaries.Length == dataTable.Rows.Count);
    }

    [Fact]
    public void DataReaderToDictionariesTest()
    {
        var dataTable = DataTableGetterHelper.GetDataTable();
        var dataReader = dataTable.ToDataReader();
        var safeDictionaries = dataReader.ToDictionaries().ToArray();

        Assert.True(safeDictionaries.Length == dataTable.Rows.Count);
    }
}