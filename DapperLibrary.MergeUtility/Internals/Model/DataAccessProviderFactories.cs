using CoreLibrary.Interfaces.Collections;
using CoreLibrary.Model.Collections;
using DapperLibrary.Model;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.OleDb;
#if NETSTANDARD
using Microsoft.Data.SqlClient;
using DapperLibrary;
using DapperLibrary.Model;
using DapperLibrary.Internals.Model;
#else
using System.Data.SqlClient;
#endif
#if NETSTANDARD
using SqlClientFactory = Microsoft.Data.SqlClient.SqlClientFactory;
#else
using SqlClientFactory = System.Data.SqlClient.SqlClientFactory;
#endif

namespace DapperLibrary.Internals.Model
{
    internal static class DataAccessProviderFactories
    {
        static DataAccessProviderFactories()
        {
            Factories = InstanceDictionary<string, DbProviderFactory>.CreateDictionary();
            AddStandardFactories();
        }

        public static IInstanceDictionary<string, DbProviderFactory> Factories { get; set; }

        public static DbProviderFactory GetFactory(string provider)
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
}
