using Microsoft.Extensions.Logging;

namespace DapperLibrary.DbContexts;

public class DapperContextDefaults
{
    private static DapperContextDefaults? instance;

    private DapperContextDefaults()
    {

    }

    public static DapperContextDefaults GetInstance(ILogger? logger)
    {
        instance ??= new DapperContextDefaults();
        instance.Logger = logger;
        return instance;
    }

    public string? ConnectionString { get; set; }

    public string? ProviderName { get; set; }
    
    public ILogger? Logger { get; set; }

}