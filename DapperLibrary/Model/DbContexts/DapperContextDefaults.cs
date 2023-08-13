namespace DapperLibrary.DbContexts;

public class DapperContextDefaults
{
    private DapperContextDefaults()
    {

    }

    public static DapperContextDefaults Instance { get; } = new DapperContextDefaults();

    public string? ConnectionString { get; set; }

    public string? ProviderName { get; set; }
}