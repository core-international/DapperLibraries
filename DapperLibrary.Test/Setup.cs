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

        _built = true;

        _defaultBuilder.ConfigureServices((_, services) =>
        {
            services.AddSingleton(new Mock<ILogger>().Object);

        });

        _services = _defaultBuilder.Build().Services;
        return _services;
    }

}