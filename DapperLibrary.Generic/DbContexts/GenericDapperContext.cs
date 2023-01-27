#if NET5_0_OR_GREATER || NET45 || NET461
using Microsoft.Extensions.Configuration;
#endif
using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;

namespace DapperLibrary.Generic.DbContexts
{
    /// <summary>
    /// Class SqlDapperContext.
    /// Implements the <see cref="DapperContext" />
    /// </summary>
    /// <seealso cref="DapperContext" />
    public class GenericDapperContext<TFactory, TRowUpdatedEventArgs> : DapperContext
        where TFactory : DbProviderFactory
        where TRowUpdatedEventArgs : RowUpdatedEventArgs
    {
#if NET35 || NET40

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericDapperContext{TFactory, TRowUpdatedEventArgs}"/> class.
        /// </summary>
        /// <param name="factory">The factory.</param>
        /// <param name="model">The model.</param>
        public GenericDapperContext(TFactory factory, DatabaseModel model) : base(new GenericProviderFactory<TFactory, TRowUpdatedEventArgs>(factory, model))
        {
        }
#endif

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericDapperContext{TFactory, TRowUpdatedEventArgs}"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="factory">The factory.</param>
        /// <param name="model">The model.</param>
        public GenericDapperContext(IConfiguration configuration, TFactory factory, DatabaseModel model) : base(new GenericProviderFactory<TFactory, TRowUpdatedEventArgs>(factory, model), configuration)
        {
        }
    }
}