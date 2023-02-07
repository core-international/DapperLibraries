using System.Data;
using DapperLibrary.Exceptions;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DapperLibrary.Test
{
    public class SaveDataTableTest
    {
        private Func<It.IsAnyType, Exception, string> _t;

        [Fact]
        public async Task TestSaveDataTable()
        {
            var dataTable = new DataTable("Temp");
            dataTable.Columns.Add("A", typeof(string));
            dataTable.Columns.Add("B", typeof(string));
            dataTable.Columns.Add("C", typeof(string));
            dataTable.Columns[0].MaxLength = 5;
            dataTable.Columns[1].MaxLength = 5;
            dataTable.Columns[2].MaxLength = 5;
            using var dapperContext = MockedSqlDapperContext.GetInstance();
            await dapperContext.CreateDataTableIfNotExistsAsync(dataTable);
            dataTable.Columns[0].MaxLength = 50;
            dataTable.Columns[1].MaxLength = 50;
            dataTable.Columns[2].MaxLength = 50;
            var dataRow = dataTable.NewRow();
            dataRow["A"] = "A";
            dataRow["b"] = "BBBBBB";
            dataRow["c"] = "CCCCCCCCCC";
            dataTable.Rows.Add(dataRow);
            var mock = new Mock<ILogger>();
            mock.Setup(x => x.Log<object>(It.IsAny<LogLevel>(), It.IsAny<EventId>(), It.IsAny<object>(),
                It.IsAny<Exception>(), It.IsAny<Func<object, Exception, string>>()));
            var context = dapperContext;
            Func<Task> act = async () =>
            {
                await context.SaveDataTableAsync(dataTable, null,10,false, mock.Object);
            };
            await act.Should().ThrowAsync<DapperContextException>();
        }

    }
}
