using DapperLibrary.Data.Statements;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.SqlServer.DbContexts;
using DapperLibrary.Tests.Helpers;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System.Data;
using System.Data.Common;
using Xunit;

namespace DapperLibrary.Tests.Statements;

[Collection("Non-Parallel Collection")]
public class ExistsExtensionTests
{
    [Fact]
    public async Task CreateDataTableAsync_CreatesTable()
    {
        // Arrange
        var dbCommandSubstitute = Substitute.For<DbCommand>();
        var dbConnectionSubstitute = Substitute.For<DbConnection>();
        dbCommandSubstitute.Connection.Returns(dbConnectionSubstitute);

        var dataTable = TestDataTableHelper.GetEmptyDataTable();
        dataTable.TableName = "TestTable";
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));

        var primaryKeySize = 10;
        var databaseModel = new SqlDatabaseModel();
        var loggerSubstitute = Substitute.For<ILogger>();
        var pauseExecution = false;

        // Act
        var createTableSql = await dbCommandSubstitute.CreateDataTableAsync(dataTable, primaryKeySize,
            databaseModel, loggerSubstitute, pauseExecution);

        // Assert
        Assert.Contains("CREATE TABLE", createTableSql);
        Assert.Contains("TestTable", createTableSql);

        await dbCommandSubstitute.Received(1).ExecuteNonQueryAsync();
#if NET35 || NET40
        await dbConnectionSubstitute.Received(1).OpenAsyncInternal(Arg.Any<IRunner>());
#else
        await dbConnectionSubstitute.Received(1).OpenAsync();
#endif
        dbConnectionSubstitute.Received(1).CloseConnection();
    }

    [Fact]
    public async Task EmptyDataTableAsync_EmptiesTable()
    {
        // Arrange
        var dbCommandSubstitute = Substitute.For<DbCommand>();
        dbCommandSubstitute.CreateParameter().Returns(Substitute.For<DbParameter>());
        dbCommandSubstitute.Parameters.Returns(Substitute.For<DbParameterCollection>());
        var dbConnectionSubstitute = Substitute.For<DbConnection>();
        dbCommandSubstitute.Connection.Returns(dbConnectionSubstitute);

        var databaseModel = new SqlDatabaseModel();
        var parameterModel = new ParameterModel();
        var tableName = "TestTable";
        var where = "Id = @Id";
        var values = new object[] { 1 };
        var pauseExecution = false;

        // Act
        var deleteCommandSql = await dbCommandSubstitute.EmptyDataTableAsync(databaseModel,
            parameterModel, tableName, where, values, pauseExecution, null);

        // Assert
        Assert.Contains("delete from", deleteCommandSql);
        Assert.Contains("TestTable", deleteCommandSql);

        await dbCommandSubstitute.Received(1).ExecuteNonQueryAsync();
    }

    [Fact]
    public async Task TableExistsAsync_ChecksTableExistence()
    {
        // Arrange
        Prepare(out var connection, out var tableName, out var schemaTable);

        connection.OpenAsync().Returns(true.FromResult());
        FinishPrepare(connection, schemaTable);

        // Act
        var tableExists = await connection.TableExistsAsync(tableName, null);

        // Assert
        Assert.True(tableExists);

        await connection.Received(1).OpenAsync();
        // ReSharper disable once MethodHasAsyncOverload
        connection.Received().Close();
    }

    private static void FinishPrepare(DbConnection connection, DataTable? schemaTable)
    {
        connection.GetSchema(Arg.Any<string>(), Arg.Any<string[]>()).Returns(schemaTable);
        connection.GetSchema(Arg.Any<string>()).Returns(schemaTable);
    }

    private static void Prepare(out DbConnection connection, out string tableName, out DataTable? schemaTable)
    {
        connection = Substitute.For<DbConnection>();
        var reader = Substitute.For<DbDataReader>();
        var command = Substitute.For<DbCommand>();
        tableName = "TestTable";
        schemaTable = TestDataTableHelper.GetEmptyDataTable();
        schemaTable.Columns.Add("TABLE_NAME", typeof(string));
        schemaTable.Rows.Add(tableName);
        reader.GetSchemaTable().Returns(schemaTable);
        command.ExecuteScalarAsync().Returns(tableName);
        command.Connection.Returns(connection);
        command.ExecuteReaderAsync().Returns(reader);
    }
}