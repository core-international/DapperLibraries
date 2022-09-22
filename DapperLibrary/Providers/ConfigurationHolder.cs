using Microsoft.Extensions.Configuration;

namespace DapperLibrary.Providers
{
    /// <summary>
    /// Class ConfigurationHolder.
    /// </summary>
    public static class ConfigurationHolder
    {
        /// <summary>
        /// Gets or sets the configuration.
        /// </summary>
        /// <value>The configuration.</value>
        public static IConfiguration Configuration { get; set; } = null!;
    }
}
