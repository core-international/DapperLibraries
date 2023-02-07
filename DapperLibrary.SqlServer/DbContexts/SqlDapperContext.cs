using System.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;
#if NET45 || NETSTANDARD || NET461
using Microsoft.Extensions.Configuration;
#endif
#if NET35 || NET40
using DapperLibrary.Interfaces;
#endif
#if NET35 || NET40 || NET45 || NET461
using ConnectionModelAlias = System.Configuration.ConnectionStringSettings;
using DapperLibrary.Internals.Extensions;

#else
using ConnectionModelAlias = DapperLibrary.Model.ConnectionModel;
using DapperLibrary.Internals.Extensions;
#endif

namespace DapperLibrary.SqlServer.DbContexts
{
    /// <summary>
    /// Class SqlDapperContext.
    /// Implements the <see cref="DapperContext" />
    /// </summary>
    /// <seealso cref="DapperContext" />
    public class SqlDapperContext : DapperContext
    {
        public static void UseSqlDapperContext()
        {
            CreateContext = connection =>
            {
                if (connection!=null && !connection.ProviderName.EndsWith(".SqlClient"))
                {
                    return null;
                }
                return new SqlDapperContext();
            };
        }

#if NET35 || NET40 || NET45 || NET461

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlDapperContext"/> class.
        /// </summary>
        public SqlDapperContext() : this(ConfigurationManager.ConnectionStrings[DefaultConnectionStringToRead])
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlDapperContext"/> class.
        /// </summary>
        /// <param name="alias">The alias.</param>
        public SqlDapperContext(System.Configuration.ConnectionStringSettings alias) : base(new SqlProviderFactory(), alias)
        {
        }
#else
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlDapperContext"/> class.
        /// </summary>
        /// <param name="alias"></param>
        public SqlDapperContext(ConnectionModel alias) : base(new SqlProviderFactory(), alias)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlDapperContext"/> class.
        /// </summary>
        /// <param name="configuration"></param>
        public SqlDapperContext(IConfiguration? configuration = null) : base(new SqlProviderFactory(), configuration)
        {
        }
#endif

    }
}