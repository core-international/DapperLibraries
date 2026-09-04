using System.Data.Common;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.Extensions.BaseTypes;

public class DbDataAdapterExtensionTests
{

    [Fact]
    public void AddTransactionsToDataAdapter_NullUpdateCommand_DoesNotThrowException()
    {
        // Arrange
        var connection = Substitute.For<DbConnection>();
        connection.BeginTransaction().Returns(Substitute.For<DbTransaction>());
        var dbDataAdapter = Substitute.For<DbDataAdapter>();

        // Act & Assert
        Assert.Null(Record.Exception(() => connection.AddTransactionsToDataAdapter(dbDataAdapter)));
    }

    [Fact]
    public void AddTransactionsToDataAdapter_NullDeleteCommand_DoesNotThrowException()
    {
        // Arrange
        var connection = Substitute.For<DbConnection>();
        connection.BeginTransaction().Returns(Substitute.For<DbTransaction>());
        var dbDataAdapter = Substitute.For<DbDataAdapter>();
        dbDataAdapter.UpdateCommand = Substitute.For<DbCommand>();

        // Act & Assert
        Assert.Null(Record.Exception(() => connection.AddTransactionsToDataAdapter(dbDataAdapter)));
    }

    [Fact]
    public void AddTransactionsToDataAdapter_AddsTransactionToCommands()
    {
        // Arrange
        var connection = Substitute.For<DbConnection>();
        connection.BeginTransaction().Returns(Substitute.For<DbTransaction>());
        var dbDataAdapter = Substitute.For<DbDataAdapter>();
        var transaction = Substitute.For<DbTransaction>();
        connection.BeginTransaction().Returns(transaction);
        dbDataAdapter.InsertCommand = Substitute.For<DbCommand>();
        dbDataAdapter.UpdateCommand = Substitute.For<DbCommand>();
        dbDataAdapter.DeleteCommand = Substitute.For<DbCommand>();

        // Act
        var result = connection.AddTransactionsToDataAdapter(dbDataAdapter);

        // Assert
        Assert.Equal(transaction, result);
        Assert.Equal(transaction, dbDataAdapter.InsertCommand.Transaction);
        Assert.Equal(transaction, dbDataAdapter.UpdateCommand.Transaction);
        Assert.Equal(transaction, dbDataAdapter.DeleteCommand.Transaction);
    }

}