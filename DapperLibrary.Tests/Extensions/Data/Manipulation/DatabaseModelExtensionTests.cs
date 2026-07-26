using System.Data;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.SqlServer.DbContexts;
using Microsoft.Extensions.Logging;
using Xunit;

namespace DapperLibrary.Tests.Extensions.Data.Manipulation;

public class DatabaseModelExtensionTests
{
    [Fact]
    public void MakeList_WithValidColumns_ReturnsCorrectList()
    {
        // Arrange
        var databaseModel = new SqlDatabaseModel();
        var columns = new[]
        {
            new DataColumn("Id", typeof(int)),
            new DataColumn("Name", typeof(string)),
            new DataColumn("Age", typeof(int))
        };
        var maxColumnLength = 50;

        // Act
        var result = databaseModel.MakeList(columns, maxColumnLength);

        // Assert
        Assert.Equal("[Id], [Name], [Age]", result);
    }

    [Fact]
    public void MakeList_WithEmptyColumns_ThrowsArgumentException()
    {
        // Arrange
        var databaseModel = new SqlDatabaseModel();
        var columns =
#if NET45
            new DataColumn[0];
#else
            Array.Empty<DataColumn>();
#endif
        var maxColumnLength = 50;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => databaseModel.MakeList(columns, maxColumnLength));
    }

    [Fact]
    public void GetCreateTableSql_WithValidTable_ReturnsCorrectSql()
    {
        // Arrange
        var databaseModel = new SqlDatabaseModel();
        var table = new DataTable("TestTable");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Age", typeof(int));
        var primaryKeySize = 50;

        // Act
        var result = databaseModel.GetCreateTableSql(table, primaryKeySize);

        // Assert
        Assert.Contains("CREATE TABLE [TestTable] (", result);
        Assert.Contains("[Id] int", result);
        Assert.Contains("[Name] nvarchar(MAX)", result);
        Assert.Contains("[Age] int", result);
    }

    [Fact]
    public void RemoveIdentifiers_WithValidValue_RemovesIdentifiers()
    {
        // Arrange
        var databaseModel = new SqlDatabaseModel();

        // Act
        var result = databaseModel.RemoveIdentifiers("[Test]");

        // Assert
        Assert.Equal("Test", result);
    }

    [Fact]
    public void RemoveIdentifiers_WithNullValue_ReturnsEmptyString()
    {
        // Arrange
        var databaseModel = new SqlDatabaseModel();

        // Act
        var result = databaseModel.RemoveIdentifiers(null);

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void RemoveIdentifiers_WithEmptyValue_ReturnsEmptyString()
    {
        // Arrange
        var databaseModel = new SqlDatabaseModel();

        // Act
        var result = databaseModel.RemoveIdentifiers(string.Empty);

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Theory]
    // A name carrying the closing delimiter must stay a single identifier: without doubling the
    // delimiter, "Orders] ; DROP TABLE Audit --" closed the quoted name and appended a statement.
    [InlineData("Orders] ; DROP TABLE Audit --", "[Orders]] ; DROP TABLE Audit --]")]
    [InlineData("a]b", "[a]]b]")]
    // A name that merely starts with the opening delimiter is not trusted as pre-quoted.
    [InlineData("[Orders]; DROP TABLE Audit --", "[[Orders]]; DROP TABLE Audit --]")]
    public void EncloseInIdentifiers_EscapesTheClosingDelimiter(string name, string expected)
    {
        // Arrange
        var databaseModel = new SqlDatabaseModel();

        // Act
        var result = databaseModel.EncloseInIdentifiers(name);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("Orders", "[Orders]")]
    [InlineData("[Orders]", "[Orders]")]
    [InlineData("[dbo].[Orders]", "[dbo].[Orders]")]
    public void EncloseInIdentifiers_LeavesWellFormedNamesUnchanged(string name, string expected)
    {
        // Arrange
        var databaseModel = new SqlDatabaseModel();

        // Act
        var result = databaseModel.EncloseInIdentifiers(name);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void EncloseInIdentifiers_WithNoName_ThrowsArgumentException(string? name)
    {
        // Arrange
        var databaseModel = new SqlDatabaseModel();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => databaseModel.EncloseInIdentifiers(name));
        Assert.Equal("name", exception.ParamName);
    }

    private class MockLogger : ILogger
    {
#pragma warning disable CS8633 // Nullability in constraints for type parameter doesn't match the constraints for type parameter in implicitly implemented interface method'.
        public IDisposable BeginScope<TState>(TState state) => throw new NotImplementedException();
#pragma warning restore CS8633 // Nullability in constraints for type parameter doesn't match the constraints for type parameter in implicitly implemented interface method'.
        public bool IsEnabled(LogLevel logLevel) => false;
#pragma warning disable CS8767 // Nullability of reference types in type of parameter doesn't match implicitly implemented member (possibly because of nullability attributes).
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter) { }
#pragma warning restore CS8767 // Nullability of reference types in type of parameter doesn't match implicitly implemented member (possibly because of nullability attributes).
    }
}