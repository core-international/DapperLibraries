using System.Data;
using CoreLibrary.Collections;
using DapperLibrary.Data.Helpers;

namespace DapperLibrary.Merge.Tests.Data.Helpers;

public class DataTableHandlerTests
{

    private static DataTable CreateSampleTable()
    {
        var table = new DataTable("People");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Age", typeof(int));

        table.Rows.Add(1, "Alice", 30);
        table.Rows.Add(2, "Bob", 40);

        return table;
    }

    [Fact]
    public void GetDataRows_ReturnsAllRows()
    {
        var table = CreateSampleTable();

        var rows = new DataTableHandler().GetDataRows(table).ToList();

        Assert.Equal(2, rows.Count);
        Assert.Equal("Alice", rows[0]["Name"]);
        Assert.Equal("Bob", rows[1]["Name"]);
    }

    [Fact]
    public void GetDataRows_ReturnsEmpty_WhenNull()
    {
        var rows = new DataTableHandler().GetDataRows(null);

        Assert.Empty(rows);
    }

    [Fact]
    public void GetDataRowValues_CreatesInstanceDictionary_WhenMissing()
    {
        var table = CreateSampleTable();

        var row = table.Rows[0];

        var result = new DataTableHandler().GetDataRowValues(
            row,
            StringComparer.OrdinalIgnoreCase);

        Assert.Equal("Alice", result!["Name"]);
        Assert.Equal(30, result["Age"]);
    }

    [Fact]
    public void GetDataRowValues_UsesCachedColumnArray_IfAlreadyExists()
    {
        var table = CreateSampleTable();
        var row = table.Rows[0];

        var instanceDict =
            InstanceDictionary<string, string[]>.CreateDictionary();

        // Pre-populate cache key
        var key = "PeopleId, Name, Age";
        instanceDict[key] = new[] { "Id", "Age" }; // intentionally out of order

        var dataTableHandler = new DataTableHandler
        {
            InstanceDictionary = instanceDict
        };
        var result = dataTableHandler.GetDataRowValues(
            row,
            StringComparer.OrdinalIgnoreCase);

        // Should use cached order: Id, Age
        Assert.Equal(2, result!.Count);
        Assert.Equal(1, result["Id"]);
        Assert.Equal(30, result["Age"]);
    }

    [Fact]
    public void GetDataRowValues_CreatesAndStoresColumnArray_IfNotInCache()
    {
        var table = CreateSampleTable();
        var row = table.Rows[0];

        var instanceDict =
            InstanceDictionary<string, string[]>.CreateDictionary();

        var key = "PeopleId, Name, Age";

        Assert.Null(instanceDict[key]);

        var dataTableHandler = new DataTableHandler
        {
            InstanceDictionary = instanceDict
        };
        var result = dataTableHandler.GetDataRowValues(
            row,
            StringComparer.Ordinal);

        // Cache should now be populated
        Assert.NotNull(instanceDict[key]);
        Assert.Equal(new[] { "Id", "Name", "Age" }, instanceDict[key]);
    }

    [Fact]
    public void GetDataRowValues_ReturnsNull_WhenDataRowIsNull()
    {
        var result = new DataTableHandler().GetDataRowValues(
            (DataRow?)null,
            StringComparer.Ordinal);

        Assert.Null(result);
    }

    [Fact]
    public void GetDataRowValues_DataTableVersion_ReturnsAllRows()
    {
        var table = CreateSampleTable();

        var results = new DataTableHandler().GetDataRowValues(
            table,
            StringComparer.OrdinalIgnoreCase).ToList();

        Assert.Equal(2, results.Count);
        Assert.Equal("Alice", results[0]!["Name"]);
        Assert.Equal("Bob", results[1]!["Name"]);
    }

    [Fact]
    public void GetDataRowValuesAsDictionaryArray_WrapsEnumerable()
    {
        var table = CreateSampleTable();

        var results = new DataTableHandler().GetDataRowValuesAsDictionaryArray(table);

        Assert.Equal(2, results.Length);
        Assert.Equal("Alice", results[0]!["Name"]);
        Assert.Equal(40, results[1]!["Age"]);
    }
}