using System.Data;
using DapperLibrary.DbContexts;
using NSubstitute;

namespace PropertyBagLibrary.Test;

public class PrimaryKeyPatchRestoreTests
{
    [Fact]
    public async Task PutGeneratedPrimaryKeyAsync_DataSet_CallsProcessColumnDelegate()
    {
        // Arrange
        var dapperContext = Substitute.For<IDapperContext>();
        var dataSet = new DataSet();
        var dataTable = new DataTable("TestTable");
        dataTable.Columns.Add("GeneratedId", typeof(string));
        dataTable.Columns.Add("HistoricalId", typeof(string));
        dataTable.Rows.Add("1", "1001");
        dataSet.Tables.Add(dataTable);

        var valueTuples = new List<(string, string)> { ("Table1", "PK1") };
        string generatedIdName = "GeneratedId";
        string historicalIdName = "HistoricalId";

        var processColumn = Substitute.For<ProcessColumnDelegate>();
        processColumn.Invoke(Arg.Any<IDapperContext>(), Arg.Any<DataColumn>(), Arg.Any<DataRow>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())!
            .Returns(Task.FromResult((true, "1001")));

        // Act
        var result = await dapperContext.PutGeneratedPrimaryKeyAsync(dataSet, valueTuples, generatedIdName, historicalIdName, processColumn);

        // Assert
        await processColumn.Received().Invoke(dapperContext, Arg.Any<DataColumn>(), Arg.Any<DataRow>(), "Table1", "PK1", generatedIdName, historicalIdName);
        Assert.Single(result);
        Assert.Equal("1001", result["TestTable"][0]);
    }

    [Fact]
    public async Task PutGeneratedPrimaryKeyAsync_DataTable_CallsProcessColumnDelegate()
    {
        // Arrange
        var dapperContext = Substitute.For<IDapperContext>();
        var dataTable = new DataTable("TestTable");
        dataTable.Columns.Add("GeneratedId", typeof(string));
        dataTable.Columns.Add("HistoricalId", typeof(string));
        dataTable.Rows.Add("1", "1001");

        var valueTuples = new List<(string, string)> { ("Table1", "PK1") };
        string generatedIdName = "GeneratedId";
        string historicalIdName = "HistoricalId";

        var processColumn = Substitute.For<ProcessColumnDelegate>();
        processColumn.Invoke(Arg.Any<IDapperContext>(), Arg.Any<DataColumn>(), Arg.Any<DataRow>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())!
            .Returns(Task.FromResult((true, "1001")));

        // Act
        var result = await dapperContext.PutGeneratedPrimaryKeyAsync(dataTable, valueTuples, generatedIdName, historicalIdName, processColumn);

        // Assert
        await processColumn.Received().Invoke(dapperContext, Arg.Any<DataColumn>(), Arg.Any<DataRow>(), "Table1", "PK1", generatedIdName, historicalIdName);
        Assert.Single(result);
        Assert.Equal("1001", result[0]);
    }

    [Fact]
    public async Task PutHistoricalPrimaryKeyAsync_DataSet_CallsProcessColumnDelegate()
    {
        // Arrange
        var dapperContext = Substitute.For<IDapperContext>();
        var dataSet = new DataSet();
        var dataTable = new DataTable("TestTable");
        dataTable.Columns.Add("GeneratedId", typeof(string));
        dataTable.Columns.Add("HistoricalId", typeof(string));
        dataTable.Rows.Add("1", "1001");
        dataSet.Tables.Add(dataTable);

        var valueTuples = new List<(string, string)> { ("Table1", "PK1") };
        string historicalIdName = "HistoricalId";
        string generatedIdName = "GeneratedId";

        var processColumn = Substitute.For<ProcessColumnDelegate>();
        processColumn.Invoke(Arg.Any<IDapperContext>(), Arg.Any<DataColumn>(), Arg.Any<DataRow>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())!
            .Returns(Task.FromResult((true, "1001")));

        // Act
        var result = await dapperContext.PutHistoricalPrimaryKeyAsync(dataSet, valueTuples, historicalIdName, generatedIdName, processColumn);

        // Assert
        await processColumn.Received().Invoke(dapperContext, Arg.Any<DataColumn>(), Arg.Any<DataRow>(), "Table1", "PK1", historicalIdName, generatedIdName);
        Assert.Single(result);
        Assert.Equal("1001", result["TestTable"][0]);
    }
}