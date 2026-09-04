using System.Collections.Generic;

namespace DapperLibrary.Configuration;

public interface IDapperConfigurationManager
{
    ISafeReadOnlyDictionary<string, DapperLibrary.Configuration.DapperConnectionStringSettings> ConnectionStrings { get; }
}