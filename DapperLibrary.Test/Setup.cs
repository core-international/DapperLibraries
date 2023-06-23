using System.Windows.Threading;
using CoreLibrary.Model.Utility.Wait;
using CoreLibrary.Utility.Wait;
using CoreLibrary.WaitUtility;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace DapperLibrary.Test;

public class Setup : Xunit.Di.Setup
{
    private readonly IHostBuilder _defaultBuilder;
    private IServiceProvider? _services;
    private bool _built;

    public Setup()
    {
        _defaultBuilder = Host.CreateDefaultBuilder();
    }


    public new IServiceProvider Services => _services ?? Build();

    private IServiceProvider Build()
    {
        if (_built)
        {
            throw new InvalidOperationException("Build can only be called once.");
        }

        TaskWaiterContainer.Dispatcher = new DispatcherWrapper((Func<DispatcherFrameWrapper>)(() =>
        {
            DispatcherFrame dispatcherFrame = new DispatcherFrame();
            return new DispatcherFrameWrapper((object)dispatcherFrame)
            {
                GetContinue = (Func<bool>)(() => dispatcherFrame.Continue),
                SetContinue = (Action<bool>)(value => dispatcherFrame.Continue = value)
            };
        }), (Action<object>)(f => Dispatcher.PushFrame((DispatcherFrame)f)));

        TaskWaiterContainer.TaskWaiter = TaskWaiter.Instance;
        _built = true;

        _defaultBuilder.ConfigureServices((_, services) =>
        {
            services.AddSingleton(new Mock<ILogger>().Object);

        });

        _services = _defaultBuilder.Build().Services;
        return _services;
    }
}