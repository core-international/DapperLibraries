using System;

namespace DapperLibrary.Model
{
    /// <summary>
    ///     Class ServiceReturnedEventArgs.
    ///     Implements the <see cref="EventArgs" />
    /// </summary>
    /// <seealso cref="EventArgs" />
    public class ServiceReturnedEventArgs : EventArgs
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ServiceReturnedEventArgs" /> class.
        /// </summary>
        /// <param name="serviceCreated">The service created.</param>
        public ServiceReturnedEventArgs(object serviceCreated)
        {
            ServiceCreated = serviceCreated;
        }

        /// <summary>
        ///     Gets the service created.
        /// </summary>
        /// <value>The service created.</value>
        public object ServiceCreated { get; }
    }
}