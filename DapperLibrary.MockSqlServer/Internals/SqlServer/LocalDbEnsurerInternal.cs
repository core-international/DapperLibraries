// ***********************************************************************
// Assembly         : DataAccessLibrary.MockSqlServer
// Author           : Piero Viano
// Created          : 01-02-2022
//
// Last Modified By : Piero Viano
// Last Modified On : 02-02-2022
// ***********************************************************************
// <copyright file="LocalDbEnsurerInternal.cs" company="Piero Viano">
//     Copyright (c) Piero Viano. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System;
using System.Configuration;
#if NET40 || NET45 || NET461
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
using System.Diagnostics;
using System.IO;
using System.Linq;
using DapperLibrary.DbContexts;
using DapperLibrary.Installation;
using DapperLibrary.Interfaces;
using DapperLibrary.MockSqlServer.Internals.Interfaces.SqlServer;
using DapperLibrary.SqlServer.DbContexts;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace DapperLibrary.MockSqlServer.Internals.SqlServer
{
    /// <summary>
    ///     Class LocalDbEnsurerInternal.
    ///     Implements the <see cref="ILocalDbEnsurer" />
    /// </summary>
    /// <seealso cref="ILocalDbEnsurer" />
    internal class LocalDbEnsurerInternal : ILocalDbEnsurer
    {
        private readonly ILogger _logger;
        private string _dbPathName;

        /// <summary>
        ///     Initializes a new instance of the <see cref="LocalDbEnsurerInternal" /> class.
        /// </summary>
        public LocalDbEnsurerInternal(ILogger? logger = null)
        {
            _logger = logger ?? NullLogger.Instance;
            ConnectionString = "Server=(LocalDB)\\MSSQLLocalDB;Integrated Security=true;";
        }

#if NET45
        public class NullLogger : ILogger, IDisposable
        {
            public static NullLogger Instance { get; } = new NullLogger();

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                
            }

            public bool IsEnabled(LogLevel logLevel)
            {
               return true;
            }

            public IDisposable BeginScope<TState>(TState state)
            {
                return this;
            }

            public void Dispose()
            {
            }
        }
#endif
        /// <summary>
        ///     Ensures the local database.
        /// </summary>
        /// <returns>DapperContext.</returns>
        public DapperContext EnsureLocalDb()
        {
            return EnsureLocalDb(null);
        }

        /// <summary>
        ///     Gets or sets the connection string.
        /// </summary>
        /// <value>The connection string.</value>
        public string ConnectionString { get; set; }

        /// <summary>
        ///     Sets the connection string.
        /// </summary>
        /// <param name="databasePath">The database path.</param>
        /// <returns>System.String.</returns>
        public string SetConnectionString(string databasePath)
        {
            ConnectionString =
                $"Server=(LocalDB)\\MSSQLLocalDB;AttachDbFilename={databasePath};Integrated Security=True;";
            return ConnectionString;
        }

        /// <summary>
        ///     Ensures the local database.
        /// </summary>
        /// <param name="databasePath">The database path.</param>
        /// <returns>DapperContext.</returns>
        public DapperContext EnsureLocalDb(string databasePath)
        {
            InstallationEnsurer.GetInstance(_logger).EnsureIsInstalled("https://download.microsoft.com/download/7/c/1/7c14e92e-bdcb-4f89-b7cf-93543e7112d1/SqlLocalDB.msi", GetKeywords());
            string connectionStringSettings;
            if (string.IsNullOrEmpty(databasePath))
            {
                connectionStringSettings = ConnectionString;
            }
            else
            {
                connectionStringSettings = SetConnectionString(databasePath);
                _dbPathName = databasePath;
                LocalDbInternal.GetInstance(_logger).CreateDatabase(_dbPathName);
            }

            var dataBase = new SqlDapperContext();
            dataBase.PatchConnectionString += (s, e) =>
            {
                e.ConnectionString = connectionStringSettings;
            };
            dataBase.Disposed += (s, e) =>
            {
                if (!string.IsNullOrEmpty(_dbPathName))
                {
                    LocalDbInternal.GetInstance(_logger).DetachDatabase(Path.GetFileNameWithoutExtension(_dbPathName));
                }
            };
            return dataBase;
        }

        private static string[] GetKeywords()
        {
            var sqlServer = "SQL Server";
            var localdb = "LocalDB";
            var keywords = new string[] { sqlServer, localdb };
            return keywords;
        }

        /// <summary>
        ///     Ensures the local database.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <param name="databasePath">The database path.</param>
        /// <returns>DapperContext.</returns>
        public DapperContext EnsureLocalDb(DateTime dateTime, out string databasePath)
        {
            return EnsureLocalDb(dateTime, "LocalDb", out databasePath);
        }

        private string Resolve(string filename)
        {
            return Environment
                .GetEnvironmentVariable("PATH")
                .Split(';')
                .FirstOrDefault(p => File.Exists(Path.Combine(p, filename)));
        }
        /// <summary>
        ///     Ensures the local database.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <param name="databasePrefix">The database prefix.</param>
        /// <param name="databasePath">The database path.</param>
        /// <returns>DapperContext.</returns>
        public DapperContext EnsureLocalDb(DateTime dateTime, string databasePrefix, out string databasePath)
        {
            var resolveExeUsingPath =
                Resolve("sqllocaldb.exe");
            var start = new ProcessStartInfo
            {
                FileName = resolveExeUsingPath,
                WindowStyle = ProcessWindowStyle.Hidden,
                CreateNoWindow = true,
                Arguments = "stop MSSQLLocalDB"
            };
            Process.Start(start)?.WaitForExit();
            start.Arguments = "delete MSSQLLocalDB";
            Process.Start(start)?.WaitForExit();
            start.Arguments = "create MSSQLLocalDB";
            Process.Start(start)?.WaitForExit();
            var saveDirectory = Environment.GetEnvironmentVariable("TEMP") ?? Environment.CurrentDirectory;
            databasePath = Path.Combine(saveDirectory,
                $"{databasePrefix}_{dateTime.ToString("yyyyMMdd_hhmmss")}.mdf");
            if (!LocalDbInternal.GetInstance(_logger).AttachExistingDb && File.Exists(databasePath))
            {
                File.Delete(databasePath);
            }

            var changeExtension = databasePath.Replace(".mdf", "_log.ldf");
            if (!LocalDbInternal.GetInstance(_logger).AttachExistingDb && File.Exists(changeExtension))
            {
                File.Delete(changeExtension);
            }

            return EnsureLocalDb(databasePath);
        }
    }
}