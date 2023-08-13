using System.Data;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;
using DapperLibrary.Progress;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

public class SaveTableInChunksUsingConnectionExtensionTests
{
    [Fact]
    public void SaveTableInChunksWithConnection_Saves_Table_In_Chunks()
    {
        // Arrange
        var context = Substitute.For<IDapperContext>();
        var dataTable = new DataTable();
        var batchSize = 100;
        IProgressNotifier? progressNotifier = null;

        // Act
        context.SaveTableInChunksWithConnection(dataTable, batchSize, progressNotifier);
    }

    [Fact]
    public void SaveTableInChunksWithConnection_With_ConnectionName_Saves_Table_In_Chunks()
    {
        // Arrange
        var context = Substitute.For<IDapperContext>();
        var connectionStringName = "TestConnection";
        var dataTable = new DataTable();
        var batchSize = 100;
        IProgressNotifier? progressNotifier = null;

        // Act
        context.SaveTableInChunksWithConnection(connectionStringName, dataTable, batchSize, progressNotifier);
    }
}