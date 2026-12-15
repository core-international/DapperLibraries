using System.Data;
using System.Data.Common;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.Factory;
using DapperLibrary.SqlServer.DbContexts;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.Internals;

public class DbCommandExtensionTests
{
    [Fact]
    public void CreateDataTable_Creates_DataTable()
    {
        // Arrange
        var dbCommand = Substitute.For<DbCommand>();
        dbCommand.Connection.Returns(Substitute.For<DbConnection>());
        var dataTable = new DataTable("TestTable");
        var primaryKeySize = 10;
        var databaseModel = new SqlDatabaseModel();
        var pauseExecute = false;
        var logger = ((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger();
        dbCommand.ExecuteNonQueryAsync().Returns(1);

        // Act
        var result = dbCommand.CreateDataTable(dataTable, primaryKeySize, databaseModel, pauseExecute, null, logger);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result);
    }

    [Fact]
    public void EmptyDataTable_Empties_DataTable()
    {
        // Arrange
        var dbCommand = Substitute.For<DbCommand>();
        dbCommand.CreateParameter().Returns(Substitute.For<DbParameter>());
        dbCommand.Connection.Returns(Substitute.For<DbConnection>());
        dbCommand.Parameters.Returns(Substitute.For<DbParameterCollection>());
        var databaseModel = new SqlDatabaseModel();
        var parameterModel = new ParameterModel();
        var tableName = "TestTable";
        var where = "Id = @Id";
        var pauseExecute = false;
        var values = new object?[] { 1 };
        dbCommand.ExecuteNonQueryAsync().Returns(1);

        // Act
        var result = dbCommand.EmptyDataTable(databaseModel, parameterModel, tableName, where, pauseExecute, null, values);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async void CreateDataTableAsync_Creates_DataTable_Async()
    {
        // Arrange
        var dbCommand = Substitute.For<DbCommand>();
        dbCommand.CreateParameter().Returns(Substitute.For<DbParameter>());
        dbCommand.Connection.Returns(Substitute.For<DbConnection>());
        dbCommand.Parameters.Returns(Substitute.For<DbParameterCollection>());
        var dataTable = new DataTable("TestTable");
        var primaryKeySize = 10;
        var databaseModel = new SqlDatabaseModel();
        var pauseExecute = false;
        var logger= ((DapperContextFactoryInternal)DapperContextFactory.Instance).GetDefaultLogger();
        dbCommand.ExecuteNonQueryAsync().Returns(1);

        // Act
        var result = await dbCommand.CreateDataTableAsync(dataTable, primaryKeySize, databaseModel, pauseExecute, null, logger);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result);
    }

    [Fact]
    public async void EmptyDataTableAsync_Empties_DataTable_Async()
    {
        // Arrange
        var dbCommand = Substitute.For<DbCommand>();
        dbCommand.CreateParameter().Returns(Substitute.For<DbParameter>());
        dbCommand.Connection.Returns(Substitute.For<DbConnection>());
        dbCommand.Parameters.Returns(Substitute.For<DbParameterCollection>());
        var databaseModel = new SqlDatabaseModel();
        var parameterModel = new ParameterModel();
        var tableName = "TestTable";
        var where = "Id = @Id";
        var pauseExecute = false;
        var values = new object?[] { 1 };
        dbCommand.ExecuteNonQueryAsync().Returns(1);

        // Act
        var result = await dbCommand.EmptyDataTableAsync(databaseModel, parameterModel, tableName, where, pauseExecute, null, values);

        // Assert
        Assert.Null(result);
    }
}