using DapperLibrary.Extensions.Data.Context;
using Xunit;

namespace DapperLibrary.Test
{
    public class DumpCommandTests
    {
        [Fact]
        public void TestDumpCommand()
        {
            using var dapperContext = MockSqlServer.DbContexts.MockedSqlDapperContext.GetInstance();
            dapperContext.DumpCommand = true;
            string commandText = String.Empty;
            dapperContext.CommandDumped += (s, e) =>
            {
                commandText = e.CommandText;
            };
            var dateTime = DateTime.Now;
            dapperContext.GetDataTable("select {0},{1}, {2}", "Test", dateTime, 4);
            Assert.Equal($"select 'Test','{dateTime.ToIso8601()}', 4", commandText);
        }
    }
}
