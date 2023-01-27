// ***********************************************************************
// Assembly         : DataAccessLibrary.MockSqlServer
// Author           : Piero Viano
// Created          : 02-02-2022
//
// Last Modified By : Piero Viano
// Last Modified On : 02-02-2022
// ***********************************************************************
// <copyright file="ILocalDb.cs" company="Piero Viano">
//     Copyright (c) Piero Viano. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

#if NET40 || NET45 || NET461
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif

namespace DapperLibrary.MockSqlServer.Internals.Interfaces.SqlServer
{
    /// <summary>
    /// Interface ILocalDb
    /// </summary>
    internal interface ILocalDb
    {
        /// <summary>
        /// Creates the database.
        /// </summary>
        /// <param name="dbPathName">Name of the database path.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        bool CreateDatabase(string dbPathName);
        /// <summary>
        /// Creates the database.
        /// </summary>
        /// <param name="dbName">Name of the database.</param>
        /// <param name="dbFileName">Name of the database file.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        bool CreateDatabase(string dbName, string dbFileName);
        /// <summary>
        /// Detaches the database.
        /// </summary>
        /// <param name="dbName">Name of the database.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        bool DetachDatabase(string dbName);
        /// <summary>
        /// Gets the local database.
        /// </summary>
        /// <param name="dbName">Name of the database.</param>
        /// <param name="dbFolder">The database folder.</param>
        /// <param name="deleteIfExists">if set to <c>true</c> [delete if exists].</param>
        /// <returns>SqlConnection.</returns>
        SqlConnection GetLocalDb(string dbName, string dbFolder, bool deleteIfExists = false);

        /// <summary>
        /// Gets a value indicating whether [attach existing database].
        /// </summary>
        /// <value><c>true</c> if [attach existing database]; otherwise, <c>false</c>.</value>
        bool AttachExistingDb { get; set; }
    }
}