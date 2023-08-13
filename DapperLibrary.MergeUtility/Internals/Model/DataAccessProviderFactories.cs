#if NETSTANDARD
using Microsoft.Data.SqlClient;
using DapperLibrary;
using DapperLibrary.Model;
using SqlClientFactory = Microsoft.Data.SqlClient.SqlClientFactory;
using DbProviderFactory = System.Data.Common.DbProviderFactory;
#elif NET461
extern alias ms;
using SqlClientFactory = ms::System.Data.SqlClient.SqlClientFactory;
using DbProviderFactory = ms::System.Data.Common.DbProviderFactory;
#else
using SqlClientFactory = System.Data.SqlClient.SqlClientFactory;
using DbProviderFactory = System.Data.Common.DbProviderFactory;
#endif
using System.Data.Odbc;
using System.Data.OleDb;
using CoreLibrary.Collections;
using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.Model;

internal static class DataAccessProviderFactories
{
    static DataAccessProviderFactories()
    {
        Factories = InstanceDictionary<string, DbProviderFactory>.CreateDictionary();
        AddStandardFactories();
    }

    public static IInstanceDictionary<string, DbProviderFactory> Factories { get; set; }

    public static DbProviderFactory? GetFactory(string provider)
    {
        return Factories[provider];
    }
    public static void AddStandardFactories()
    {
        Factories.Add(StandardProviders.SqlClient, SqlClientFactory.Instance);
        Factories.Add(StandardProviders.OleDb, OleDbFactory.Instance);
        Factories.Add(StandardProviders.Odbc, OdbcFactory.Instance);
    }

}