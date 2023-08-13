#if NET35 || NET40
using System.Collections.Generic;

namespace DapperLibrary.Configuration
{
    public interface IConfiguration
    {
        string this[string key] { get; set; }

        IEnumerable<IConfigurationSection> GetChildren();

        string GetConnectionString(string connectionStringName);

        IChangeToken GetReloadToken();

        IConfigurationSection GetSection(string key);
    }
}
#endif