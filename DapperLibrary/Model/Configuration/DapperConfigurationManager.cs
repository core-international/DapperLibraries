#if NET461 || NET35|| NET40 || NET45 || NET461
extern alias ms;
using ConfigurationManager = ms::System.Configuration.ConfigurationManager;
using ConnectionStringSettings = ms::System.Configuration.ConnectionStringSettings;
#else
using ConfigurationManager = System.Configuration.ConfigurationManager;
using ConnectionStringSettings = System.Configuration.ConnectionStringSettings;
#endif
using System;
using System.Collections.Generic;
using System.Linq;
#pragma warning disable CS8619 // Nullability of reference types in value doesn't match target type.

namespace DapperLibrary.Configuration;

public class DapperConfigurationManager : IDapperConfigurationManager
{
    public string? DefaultProvider { get; }

    public static List<Func<SafeDictionary<string, DapperConnectionStringSettings>>> GetDapperConnectionStringSettings =
    [
        () =>
        {
            var connectionStringSettingsArray = ConfigurationManager.ConnectionStrings.Cast<ConnectionStringSettings>().ToArray();
            var dapperConnectionStringSettingsMap = connectionStringSettingsArray
                .Where(x => !string.IsNullOrEmpty(x?.Name))
                .ToDictionary(x => x.Name, x => (DapperConnectionStringSettings)x);
            var connectionStringSettingsMap = (SafeDictionary<string, DapperConnectionStringSettings>)dapperConnectionStringSettingsMap;
            return connectionStringSettingsMap;
        }
    ];

    public DapperConfigurationManager(string? defaultProvider)
    {
        DefaultProvider = defaultProvider;
    }

    public ISafeReadOnlyDictionary<string, DapperLibrary.Configuration.DapperConnectionStringSettings> ConnectionStrings
    {
        get
        {
            var dictionaries = GetDapperConnectionStringSettings.Select(s => s.Invoke()).ToArray();
            var dapperConnectionStringSettingsMap = dictionaries.FirstOrDefault();
            if (dapperConnectionStringSettingsMap != null)
            {
                foreach (var dictionary in dictionaries.Skip(1))
                {
                    foreach (var key in dictionary.Keys)
                    {
                        if (dapperConnectionStringSettingsMap.ContainsKey(key))
                        {
                            dapperConnectionStringSettingsMap[key] = dictionary[key];
                        }
                        else
                        {
                            dapperConnectionStringSettingsMap.Add(key, dictionary[key]);
                        }
                    }
                }
            }
            dapperConnectionStringSettingsMap ??= new SafeDictionary<string, DapperConnectionStringSettings>();
            if (string.IsNullOrEmpty(DefaultProvider))
            {
                return dapperConnectionStringSettingsMap;
            }

            foreach (var key in dapperConnectionStringSettingsMap.Keys.Where(key =>
                         string.IsNullOrEmpty(dapperConnectionStringSettingsMap[key]?.ProviderName)))
            {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                dapperConnectionStringSettingsMap[key].ProviderName = DefaultProvider;
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            }
            return dapperConnectionStringSettingsMap;
        }
    }
}