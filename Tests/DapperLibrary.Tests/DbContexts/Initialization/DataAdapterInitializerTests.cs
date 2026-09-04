using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Initialization;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer;
using DapperLibrary.Tests.Helpers;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.Tests.DbContexts.Initialization;

[Collection("Non-Parallel Collection")]
public class DataAdapterInitializerTests
{
    [Fact]
    public async Task InitializeDataAdapterAsync_InvokesInitializeDataAdapterWithConnectionAsync()
    {
        // Arrange
        using var context = MockedSqlDapperContext.GetInstance();
        var dataTable = TestDataTableHelper.GetDataTable();
        await context.CreateDataTableIfNotExistsAsync(dataTable);
        var initializer = new DataAdapterInitializer();

        // Act
        await initializer.InitializeDataAdapterAsync(context, dataTable);
        var sql = await context.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }

    [Fact]
    public async Task InitializeDataAdapterWithConnectionAsync_InvokesGetInsertCommandEvent()
    {
        await TestInitializeCommandAsync((initializer, dataAdapter) =>
        {
            initializer.GetInsertCommand += (_, args) => args.Command = dataAdapter.InsertCommand!;
        });
    }

    [Fact]
    public async Task InitializeDataAdapterWithConnectionAsync_InvokesGetUpdateCommandEvent()
    {
        await TestInitializeCommandAsync((initializer, dataAdapter) =>
        {
            initializer.GetUpdateCommand += (_, args) => args.Command = dataAdapter.UpdateCommand!;
        });
    }

    [Fact]
    public async Task InitializeDataAdapterWithConnectionAsync_InvokesGetDeleteCommandEvent()
    {
        await TestInitializeCommandAsync((initializer, dataAdapter) =>
        {
            initializer.GetDeleteCommand += (_, args) => args.Command = dataAdapter.DeleteCommand!;
        });
    }

    private async Task TestInitializeCommandAsync(Action<DataAdapterInitializer, DbDataAdapter> subscribeToEvent)
    {
        // Arrange
        using var dapperContext = MockedSqlDapperContext.GetInstance();
        var initializer = new DataAdapterInitializer();
        var dataTable = TestDataTableHelper.GetDataTable();
        await dapperContext.CreateDataTableIfNotExistsAsync(dataTable);
        var providerFactory = new SqlProviderFactory();

        var dataAdapter = providerFactory.CreateDataAdapter();
        subscribeToEvent(initializer, dataAdapter);

        // Act
        await initializer.InitializeDataAdapterAsync(dapperContext, "connectionStringName", dataTable);
        var sql = await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert
        Assert.False(string.IsNullOrEmpty(sql));
    }
}
