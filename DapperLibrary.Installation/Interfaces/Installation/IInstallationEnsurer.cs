// ***********************************************************************
// Assembly         : DataAccessLibrary.Installation
// Author           : Piero Viano
// Created          : 03-02-2022
//
// Last Modified By : Piero Viano
// Last Modified On : 03-02-2022
// ***********************************************************************
// <copyright file="IInstallationEnsurer.cs" company="Piero Viano">
//     Copyright (c) Piero Viano. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Collections.Generic;

namespace DapperLibrary.Interfaces.Installation
{
    /// <summary>
    ///     Interface IInstallationEnsurer
    /// </summary>
    public interface IInstallationEnsurer
    {
        /// <summary>
        ///     Ensures the is installed.
        /// </summary>
        /// <param name="urlOrPath">The URL or path.</param>
        /// <param name="keywords">The keywords.</param>
        void EnsureIsInstalled(string urlOrPath, params string[] keywords);

        /// <summary>
        ///     Gets the installed apps.
        /// </summary>
        /// <returns>List&lt;System.String&gt;.</returns>
        List<string> GetInstalledApps();
    }
}