// ***********************************************************************
// Assembly         : DapperLibrary.MockSqlServer
// Author           : Piero Viano
// Created          : 02-02-2022
//
// Last Modified By : Piero Viano
// Last Modified On : 02-02-2022
// ***********************************************************************
// <copyright file="LocalDbInternal.cs" company="Piero Viano">
//     Copyright (c) Piero Viano. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System;
using System.IO;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.MockSqlServer.Internals.Interfaces.SqlServer;
using Microsoft.Extensions.Logging;
#if NET40 || NET45 || NET461
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif

namespace DapperLibrary.MockSqlServer.Internals.SqlServer
{
    /// <summary>
    ///     Class LocalDbInternal.
    ///     Implements the <see cref="ILocalDb" />
    /// </summary>
    /// <seealso cref="ILocalDb" />
    internal class LocalDbInternal : ILocalDb
    {
        private readonly ILogger? _logger;
        private static LocalDbInternal? _dbInternal;

        /// <summary>
        ///     Prevents a default instance of the <see cref="LocalDbInternal" /> class from being created.
        /// </summary>
        private LocalDbInternal(ILogger? logger = null)
        {
            _logger = logger;
            AttachExistingDb = true;
        }

        /// <summary>
        ///     Creates the database.
        /// </summary>
        /// <param name="dbPathName">Name of the database path.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool CreateDatabase(string dbPathName)
        {
            return CreateDatabase(Path.GetFileNameWithoutExtension(dbPathName), dbPathName);
        }

        /// <summary>
        ///     Creates the database.
        /// </summary>
        /// <param name="dbName">Name of the database.</param>
        /// <param name="dbFileName">Name of the database file.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool CreateDatabase(string dbName, string dbFileName)
        {
            try
            {
                using (var dataBase = new LocalDbEnsurerInternal(_logger).EnsureLocalDb())
                {
                    if (File.Exists(dbFileName))
                    {
                        if (AttachExistingDb)
                        {
                            dataBase.SetData(
                                $@"if(select count(1) from sys.sysdatabases where name='{dbName}')=0 CREATE DATABASE {dataBase.EncloseInIdentifiers(dbName)} ON ( FILENAME = N'{dbFileName}' ) FOR ATTACH");
                            return true;
                        }

                        if (DetachDatabase(dbName))
                        {
                            File.Delete(dbFileName);
                        }
                    }

                    try
                    {
                        if (!File.Exists(dbFileName))
                        {
                            dataBase.SetData($"if(select count(1) from master.sys.sysdatabases where name='{dbName}')>0 EXEC master.dbo.sp_detach_db @dbname = N'{dbName}'");
                        }
                        dataBase.SetData($"if(select count(1) from sys.sysdatabases where name='{dbName}')>0 DROP DATABASE IF EXISTS {dataBase.EncloseInIdentifiers(dbName)}");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                        try
                        {
                            dataBase.SetData($"if(select count(1) from master.sys.sysdatabases where name='{dbName}')>0 EXEC master.dbo.sp_detach_db @dbname = N'{dbName}'");
                        }
                        catch (Exception exception)
                        {
                            Console.WriteLine(exception);
                        }
                    }
                    if (File.Exists(dbFileName))
                    {
                        File.Delete(dbFileName);
                    }

                    var changeExtension = dbFileName.Substring(0, dbFileName.Length - 4) + "_log.ldf";
                    if (File.Exists(changeExtension))
                    {
                        File.Delete(changeExtension);
                    }
                    dataBase.SetData(string.Format("CREATE DATABASE {0} ON (NAME = N'{2}', FILENAME = '{1}')", dataBase.EncloseInIdentifiers(dbName),
                        dbFileName, dbName));
                }

                if (File.Exists(dbFileName))
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error creating database");
                return false;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether [attach existing database].
        /// </summary>
        /// <value><c>true</c> if [attach existing database]; otherwise, <c>false</c>.</value>
        public bool AttachExistingDb { get; set; }

        /// <summary>
        ///     Detaches the database.
        /// </summary>
        /// <param name="dbName">Name of the database.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool DetachDatabase(string dbName)
        {
            try
            {
                using (var localDb = new LocalDbEnsurerInternal(_logger).EnsureLocalDb())
                {
                    var changeExtension = localDb.GetScalar<string>(
                        "SELECT name FROM sys.master_files WHERE database_id = db_id() AND type = 1");
                    localDb.SetData($"alter database {localDb.EncloseInIdentifiers(dbName)} set single_user with rollback immediate");
                    localDb.SetData(string.Format("exec sp_detach_db '{0}'", dbName));
                    if (File.Exists(changeExtension))
                    {
                        File.Delete(changeExtension);
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error detaching database");
                return false;
            }
        }

        /// <summary>
        ///     Gets the local database.
        /// </summary>
        /// <param name="dbName">Name of the database.</param>
        /// <param name="dbFolder">The database folder.</param>
        /// <param name="deleteIfExists">if set to <c>true</c> [delete if exists].</param>
        /// <returns>SqlConnection.</returns>
        public SqlConnection GetLocalDb(string dbName, string dbFolder, bool deleteIfExists = false)
        {
            try
            {
                var mdfFilename = dbName + ".mdf";
                var dbFileName = Path.Combine(dbFolder, mdfFilename);
                var logFileName = Path.Combine(dbFolder, string.Format("{0}_log.ldf", dbName));
                // Create Data Directory If It Doesn't Already Exist.
                if (!Directory.Exists(dbFolder))
                {
                    Directory.CreateDirectory(dbFolder);
                }

                // If the file exists, and we want to delete old data, remove it here and create a new database.
                if (File.Exists(dbFileName) && deleteIfExists)
                {
                    if (File.Exists(logFileName))
                    {
                        File.Delete(logFileName);
                    }

                    File.Delete(dbFileName);
                    CreateDatabase(dbName, dbFileName);
                }
                // If the database does not already exist, create it.
                else if (!File.Exists(dbFileName))
                {
                    CreateDatabase(dbName, dbFileName);
                }

                // Open newly created, or old database.
                var connectionString =
                    string.Format(
                        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDBFileName={1};Initial Catalog={0};Integrated Security=True;",
                        dbName, dbFileName);
                var connection = new SqlConnection(connectionString);
                connection.Open();
                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in getting local db");
                return null;
            }
        }

        /// <summary>
        ///     Gets the instance.
        /// </summary>
        /// <returns>The instance.</returns>
        public static LocalDbInternal GetInstance(ILogger? logger = null)
        {
            return _dbInternal ?? (_dbInternal = new LocalDbInternal(logger));
        }
    }
}