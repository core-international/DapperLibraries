using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Tests.TestHelpers;
using Xunit;

namespace DapperLibrary.Tests.DbContexts;

[Collection("Non-Parallel Collection")]
public class StoredProcedureCommandTests
{
    [Fact]
    public void SetData_KeepsTheCommandType()
    {
        var provider = new RecordingProviderFactory();
        using var context = provider.CreateContext();

        context.Operations.SetData("MyProc {0}", CommandType.StoredProcedure, "a");

        Assert.Equal(CommandType.StoredProcedure, provider.Last.Type);
        Assert.Equal("MyProc", provider.Last.Text);
        Assert.Equal(new object?[] { "a" }, provider.Last.Values);
    }

    [Fact]
    public async Task SetDataAsync_KeepsTheCommandType()
    {
        var provider = new RecordingProviderFactory();
        using var context = provider.CreateContext();

        await context.Operations.SetDataAsync("MyProc {0}", CommandType.StoredProcedure, "a");

        Assert.Equal(CommandType.StoredProcedure, provider.Last.Type);
        Assert.Equal("MyProc", provider.Last.Text);
    }

    [Fact]
    public void AProcedureWithoutParameters_IsCalledByName()
    {
        var provider = new RecordingProviderFactory();
        using var context = provider.CreateContext();

        context.Operations.SetData("dbo.MyProc", CommandType.StoredProcedure);
        context.Operations.GetScalar<object>("dbo.MyProc", CommandType.StoredProcedure);
        context.Operations.GetDataReader("dbo.MyProc", CommandType.StoredProcedure)?.Dispose();

        Assert.Equal(3, provider.Commands.Count);
        Assert.All(provider.Commands, c =>
        {
            Assert.Equal(CommandType.StoredProcedure, c.Type);
            Assert.Equal("dbo.MyProc", c.Text);
            Assert.Empty(c.Names);
        });
    }

    [Fact]
    public void PrepareDynamicParameters_AcceptsAProcedureWithoutParameters()
    {
        using var context = new RecordingProviderFactory().CreateContext();

        var (text, _, _, _) = context.ParameterModel.PrepareDynamicParameters(context,
            CommandType.StoredProcedure, "dbo.MyProc");

        Assert.Equal("dbo.MyProc", text);
    }
}
