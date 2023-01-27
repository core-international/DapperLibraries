using System.Data;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.Test
{
    public class DataReaderTests
    {
        [Fact]
        public async Task GetDataReaderTests()
        {
            var dataTable = new DataTable("Temp");
            dataTable.Columns.Add("A");
            dataTable.Columns.Add("B");
            dataTable.Columns.Add("C");
            var dataRow = dataTable.NewRow();
            dataRow["A"] = "A";
            dataRow["b"] = "B";
            dataRow["c"] = "C";
            dataTable.Rows.Add(dataRow);
            bool readAsync;
            using (var dataBase = MockedSqlDapperContext.GetInstance())
            {
                await dataBase.DropTableIfExistsAsync(dataTable).ConfigureAwait(false);
                int primaryKeySize = 100;
                await dataBase.CreateDataTableIfNotExistsAsync(dataTable, primaryKeySize, null).ConfigureAwait(false);
                await dataBase.SaveDataTableAsync(dataTable).ConfigureAwait(false);
                var tableName = dataTable.TableName;
                var reader = await dataBase.GetDataReaderAsync($"SELECT * FROM {tableName}").ConfigureAwait(false);
                readAsync = await reader.ReadAsync();

                await dataBase.DropTableIfExistsAsync(dataTable).ConfigureAwait(false);
            }
            Assert.True(readAsync);
        }
    }
}
