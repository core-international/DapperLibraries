using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions.Data.Manipulation
{
    public static class DapperExtension
    {
        /// <summary>
        /// Removes the identifiers.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public static string RemoveIdentifiers(this DapperContext context, string? value)
        {
            return context.DatabaseModel.RemoveIdentifiers(value);
        }

        /// <summary>
        /// Removes the identifiers.
        /// </summary>
        /// <param name="contextDatabaseModel">The context database model.</param>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public static string RemoveIdentifiers(this DatabaseModel contextDatabaseModel, string? value)
        {
            return value.TrimStart(contextDatabaseModel.BeginDelimiter).TrimEnd(contextDatabaseModel.EndDelimiter);
        }

    }
}
