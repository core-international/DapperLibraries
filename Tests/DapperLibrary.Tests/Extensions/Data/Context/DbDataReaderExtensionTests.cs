using System.Data.Common;
using DapperLibrary.Factory;
using DapperLibrary.Tests.Helpers;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.Extensions.Data.Context;

internal class TestBehaviorHelper : Behavior { }

[Collection("Non-Parallel Collection")]
public class DbDataReaderExtensionTests
{
    [Fact]
    public void CloseDataReader_Removes_Connection_From_Dapper_Context()
    {
        // Arrange
        var reader = Substitute.For<DbDataReader>();
        var connection = Substitute.For<DbConnection>();
        var dapperContext = TestDapperContext.GetInstance();
        var dapperContextInternal = new TestDapperContext();
        var commandBehaviorHelper = new TestBehaviorHelper();
        var connections = new Dictionary<string, List<ConnectionWithDataReader>>
        {
            { "key", new List<ConnectionWithDataReader> { new ConnectionWithDataReader(connection, dapperContext?.GetConnectionString()??string.Empty, reader) } }
        };

        dapperContextInternal.Behavior = commandBehaviorHelper;
        commandBehaviorHelper.Connections = connections;
        DapperContextFactory.Instance.DapperContexts.Clear();
        if(dapperContext != null)
        {
            DapperContextFactory.Instance.DapperContexts.Add(dapperContext);
        }

        // Act
        reader.CloseDataReader();
    }
}