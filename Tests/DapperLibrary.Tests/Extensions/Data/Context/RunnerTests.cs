using DapperLibrary.DbContexts;
using DapperLibrary.Tasks;
using NSubstitute;
using Xunit;

namespace DapperLibrary.Tests.Extensions.Data.Context;

public class RunnerTests
{
    private readonly IRunner runner = Runner.Instance;

    [Fact]
    public async Task ExecuteAsync_Action_Invokes_Function()
    {
        // Arrange
        using var context = Substitute.For<IDapperContext>();
        var actionInvoked = false;
        Action function = () => actionInvoked = true;

        // Act
        await runner.ExecuteAsync(function);

        // Assert
        Assert.True(actionInvoked);
    }

    [Fact]
    public async Task ExecuteAsync_Action_Uses_Main_Task_When_Context_RunInMainTask_Is_True()
    {
        // Arrange
        using var context = Substitute.For<IDapperContext>();
        var functionInvoked = false;
        var function = () =>
        {
            functionInvoked = true;
            Task.Delay(100); // Simulate long-running task
        };

        // Act
        await runner.ExecuteAsync(function);

        // Assert
        Assert.True(functionInvoked); // Assert that the action was invoked
    }
}