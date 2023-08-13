using System.Data;
using DapperLibrary.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

public class SaveDataTableTest
{
    [Fact]
    public async Task TestSaveDataTable()
    {
        // Arrange
        var dataTable = new DataTable($"Temp{Guid.NewGuid().ToString().Replace("-","")}");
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
        
        // Assert
        Func<Task> act = async () =>
        {
            await context.SaveDataTableAsync(dataTable, null, 10, false, mock);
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