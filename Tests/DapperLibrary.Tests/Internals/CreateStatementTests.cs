using DapperLibrary.Data;
using DapperLibrary.Data.Statements;
using DapperLibrary.Tests.Helpers;
using Xunit;

namespace DapperLibrary.Tests.Internals;

[Collection("Non-Parallel Collection")]
public class CreateStatementTests
{
    [Fact]
    public void CreateInsert_Generates_Correct_CommandText_And_Parameters()
    {
        // Arrange
        var tableName = "TestTable";
        var fieldNames = new[] { "Id", "Name", "Age" };
        var isAutoIncrement = new[] { true, false, false };

        var dapperContext = TestDapperContext.GetInstance();
        var parameterPrefix = "@";
        if (dapperContext != null)
        {
            dapperContext.ParameterModel.ParameterPrefix = parameterPrefix;

            var databaseModel = dapperContext.DatabaseModel;

            var createHelper = new CreateStatement(dapperContext);

            // Act
            var commandText = createHelper.CreateInsert(databaseModel, tableName, fieldNames, isAutoIncrement,
                out var parameters);

            // Assert
            Assert.Equal("insert into [TestTable] ([Name], [Age]) values (@Name, @Age)", commandText);

            Assert.Collection(parameters,
                p => Assert.Equal("@Id", p.Name),
                p => Assert.Equal("@Name", p.Name),
                p => Assert.Equal("@Age", p.Name));
        }
    }

    // Add more test cases as needed
}