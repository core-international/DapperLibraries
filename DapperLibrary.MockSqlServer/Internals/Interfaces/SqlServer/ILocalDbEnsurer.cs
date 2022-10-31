// ***********************************************************************
// Assembly         : DataAccessLibrary.MockSqlServer
// Author           : Piero Viano
// Created          : 01-02-2022
//
// Last Modified By : Piero Viano
// Last Modified On : 02-02-2022
// ***********************************************************************
// <copyright file="ILocalDbEnsurer.cs" company="Piero Viano">
//     Copyright (c) Piero Viano. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System;
using DapperLibrary.DbContexts;

namespace DapperLibrary.MockSqlServer.Internals.Interfaces.SqlServer
{
    /// <summary>
    ///     Interface ILocalDbEnsurer
    /// </summary>
    internal interface ILocalDbEnsurer
    {
        /// <summary>
        ///     Gets or sets the connection string.
        /// </summary>
        /// <value>The connection string.</value>
        string ConnectionString { get; set; }

        /// <summary>
        ///     Ensures the local database.
        /// </summary>
        /// <returns>DapperContext.</returns>
        DapperContext EnsureLocalDb();

        /// <summary>
        ///     Ensures the local database.
        /// </summary>
        /// <param name="databasePath">The database path.</param>
        /// <returns>DapperContext.</returns>
        DapperContext EnsureLocalDb(string databasePath);

        /// <summary>
        ///     Ensures the local database.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <param name="databasePath">The database path.</param>
        /// <returns>DapperContext.</returns>
        DapperContext EnsureLocalDb(DateTime dateTime, out string databasePath);

        /// <summary>
        /// Ensures the local database.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <param name="databasePrefix">The database prefix.</param>
        /// <param name="databasePath">The database path.</param>
        /// <returns>DapperContext.</returns>
        DapperContext EnsureLocalDb(DateTime dateTime, string databasePrefix, out string databasePath);

        /// <summary>
        ///     Sets the connection string.
        /// </summary>
        /// <param name="databasePath">The database path.</param>
        /// <returns>System.String.</returns>
        string SetConnectionString(string databasePath);
    }
}