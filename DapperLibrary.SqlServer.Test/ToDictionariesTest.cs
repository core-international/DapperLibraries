using System.Linq;
using DapperLibrary.Data.Manipulation;
using DapperLibrary.SqlServer.Test.Helpers;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class ToDictionariesTest
{

    [Fact]
    public void DataTableToDictionariesTest()
    {
        var dataTable = DataTableGetterHelper.GetDataTable();
        var safeDictionaries = dataTable.ToDictionaries().ToArray();

        Assert.True(safeDictionaries.Length == (dataTable.Rows.Count));
    }

    [Fact]
    public void DataReaderToDictionariesTest()
    {
        var dataTable = DataTableGetterHelper.GetDataTable();
        var dataReader = dataTable.ToDataReader();
        var safeDictionaries = dataReader.ToDictionaries().ToArray();

        Assert.True(safeDictionaries.Length == (dataTable.Rows.Count));
    }
}