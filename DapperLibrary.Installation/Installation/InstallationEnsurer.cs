// ***********************************************************************
// Assembly         : DataAccessLibrary.Installation
// Author           : Piero Viano
// Created          : 03-02-2022
//
// Last Modified By : Piero Viano
// Last Modified On : 03-02-2022
// ***********************************************************************
// <copyright file="InstallationEnsurer.cs" company="Piero Viano">
//     Copyright (c) Piero Viano. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using DapperLibrary.Interfaces.Installation;
using DapperLibrary.Internals.Installation;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Installation
{
    /// <summary>
    ///     Class InstallationEnsurer.
    /// </summary>
    public class InstallationEnsurer
    {
        /// <summary>
        /// The instance
        /// </summary>
        private static IInstallationEnsurer _instance;

        /// <summary>
        ///     Gets the instance.
        /// </summary>
        /// <returns>The instance.</returns>
        public static IInstallationEnsurer GetInstance(ILogger logger)
        {
            return _instance ?? (_instance = new InstallationEnsurerInternal(logger));
        }
    }
}
