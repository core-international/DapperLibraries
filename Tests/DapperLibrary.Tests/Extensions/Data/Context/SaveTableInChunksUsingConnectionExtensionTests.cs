using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Tests.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.Extensions.Data.Context;

public class SaveTableInChunksUsingConnectionExtensionTests
{
    [Fact]
    public void SaveTableInChunksWithConnection_Saves_Table_In_Chunks()
    {
        // Arrange
        var context = Substitute.ForPartsOf<TestDapperContext>();
        var dataTable = new DataTable();
        var batchSize = 100;

        // Act
        context.SaveDataTableInChunks(dataTable, batchSize);
    }

    [Fact]
    public void SaveTableInChunksWithConnection_With_ConnectionName_Saves_Table_In_Chunks()
    {
        // Arrange
        var context = Substitute.ForPartsOf<TestDapperContext>();
        var connectionStringName = "TestConnection";
        var dataTable = new DataTable();
        var batchSize = 100;

        // Act
        context[connectionStringName].SaveDataTableInChunks(dataTable, batchSize);
    }
}