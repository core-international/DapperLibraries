using System;

namespace DapperLibrary.Model
{
    /// <summary>
    ///     Class ConnectionStringEventArgs.
    ///     Implements the <see cref="EventArgs" />
    /// </summary>
    /// <seealso cref="EventArgs" />
    public class ConnectionStringEventArgs : EventArgs
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ConnectionStringEventArgs" /> class.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public ConnectionStringEventArgs(string connectionString)
        {
            ConnectionString = connectionString;
        }

        /// <summary>
        ///     Gets or sets the connection string.
        /// </summary>
        /// <value>The connection string.</value>
        public string ConnectionString { get; set; }
    }
}