using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.Extensions.Data.Context;

[Collection("Non-Parallel Collection")]
public class SaveDataTableTest
{
    [Fact]
    public async Task TestSaveDataTable()
    {
        // Arrange
        var dataTable = new DataTable($"Temp{Guid.NewGuid().ToString().Replace("-", "")}");
        dataTable.Columns.Add("A", typeof(string));
        dataTable.Columns.Add("B", typeof(string));
        dataTable.Columns.Add("C", typeof(string));
        dataTable.Columns[0].MaxLength = 5;
        dataTable.Columns[1].MaxLength = 5;
        dataTable.Columns[2].MaxLength = 5;
        using var dapperContext = MockedSqlDapperContext.GetInstance();

        // Act
        await dapperContext.CreateDataTableIfNotExistsAsync(dataTable);
        dataTable.Columns[0].MaxLength = 50;
        dataTable.Columns[1].MaxLength = 50;
        dataTable.Columns[2].MaxLength = 50;
        var dataRow = dataTable.NewRow();
        dataRow["A"] = "A";
        dataRow["b"] = "BBBBBB";
        dataRow["c"] = "CCCCCCCCCC";
        dataTable.Rows.Add(dataRow);
        var mock = Substitute.For<ILogger>();
        mock.Log(Arg.Any<LogLevel>(), Arg.Any<EventId>(), Arg.Any<object>(),
            Arg.Any<Exception>(), Arg.Any<Func<object, Exception, string>>()!);
        var context = dapperContext;
        context.DatabaseModel.Logger = mock;

        // Assert
        var act = async () =>
        {
            await context.Operations.SaveDataTableAsync(dataTable, null, 10, false);
        };
#if NET45
        try
        {
            await act();
        }
        catch (DapperContextException e)
        {
            Console.WriteLine(e);
        }
#else
        await Assert.ThrowsAsync<DapperContextException>(act.Invoke);
#endif
    }

}