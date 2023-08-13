using System.ComponentModel;
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Test.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Test.Extensions.Data.Context;

internal class TestDapperContextInternal : IDapperContextInternal
{
    public void OnBeforeSaveTable(CancelEventArgs e)
    {
    }

    public CommandBehaviorHandler? CommandBehaviorHelper { get; set; }
}

internal class TestCommandBehaviorHelper : CommandBehaviorHandler { }

public class DbDataReaderExtensionTests
{
    [Fact]
    public void CloseDataReader_Removes_Connection_From_Dapper_Context()
    {
        // Arrange
        var reader = Substitute.For<DbDataReader>();
        var connection = Substitute.For<DbConnection>();
        var dapperContext = TestDapperContext.GetInstance();
        var dapperContextInternal = new TestDapperContextInternal();
        var commandBehaviorHelper = new TestCommandBehaviorHelper();
        var connections = new Dictionary<string, List<Tuple<DbConnection, DbDataReader?>>>
        {
            { "key", new List<Tuple<DbConnection, DbDataReader?>> { Tuple.Create(connection, reader) } }
        };

        dapperContextInternal.CommandBehaviorHelper = commandBehaviorHelper;
        commandBehaviorHelper.Connections = connections;
        DapperContext.Instances.Clear();
        DapperContext.Instances.Add(dapperContext);

        // Act
        reader.CloseDataReader();
    }
}