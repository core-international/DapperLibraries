#if NET35 || NET40 || NET45 || NET461
extern alias ms;
using ConnectionStringSettings = ms::System.Configuration.ConnectionStringSettings;
#else
using ConnectionStringSettings = System.Configuration.ConnectionStringSettings;
#endif

namespace DapperLibrary.Configuration;

public sealed class DapperConnectionStringSettings
{
    private readonly ConnectionStringSettings _settings;

    public static implicit operator DapperConnectionStringSettings(ConnectionStringSettings settings)
    {
        return new DapperConnectionStringSettings(settings);
    }

    public static implicit operator ConnectionStringSettings(DapperConnectionStringSettings dapperSettings)
    {
        return new ConnectionStringSettings(dapperSettings.Name, dapperSettings.ConnectionString, dapperSettings.ProviderName);
    }

    public DapperConnectionStringSettings(): this(new ConnectionStringSettings())
    {
    }

    public DapperConnectionStringSettings(ConnectionStringSettings settings)
    {
        _settings = settings;
    }

    public DapperConnectionStringSettings(string name, string connectionString)
        : this(new ConnectionStringSettings(name, connectionString))
    {
        Name = name;
        ConnectionString = connectionString;
    }

    public DapperConnectionStringSettings(string? name, string? connectionString, string? providerName)
        : this(new ConnectionStringSettings(name, connectionString, providerName))
    {
        Name = name;
        ConnectionString = connectionString;
        ProviderName = providerName;
    }

    public string? Name
    {
        get => _settings?.Name;
        set => _settings?.Name = value;
    }

    public string? ConnectionString
    {
        get => _settings?.ConnectionString;
        set => _settings?.ConnectionString = value;
    }

    public string? ProviderName
    {
        get => _settings?.ProviderName;
        set => _settings?.ProviderName = value;
    }

    public override string ToString()
    {
        return ConnectionString ?? string.Empty;
    }
}