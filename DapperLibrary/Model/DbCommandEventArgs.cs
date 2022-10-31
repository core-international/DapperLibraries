using System;
using System.Data.Common;

namespace DapperLibrary.Model
{
    /// <summary>
    ///     Class DbCommandEventArgs.
    ///     Implements the <see cref="EventArgs" />
    /// </summary>
    /// <seealso cref="EventArgs" />
    public class DbCommandEventArgs : EventArgs
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DbCommandEventArgs" /> class.
        /// </summary>
        /// <param name="command">The connection string.</param>
        public DbCommandEventArgs(DbCommand command)
        {
            Command = command;
        }

        /// <summary>
        ///     Gets or sets the connection string.
        /// </summary>
        /// <value>The connection string.</value>
        public DbCommand Command { get; set; }
    }
}