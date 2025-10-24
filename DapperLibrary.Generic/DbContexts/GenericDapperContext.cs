using System.Data.Common;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
#if NETSTANDARD2_1 || NET45 || NET461
using Microsoft.Extensions.Configuration;
#endif

#if NET35 || NET40 || NET45
#endif

namespace DapperLibrary.Generic.DbContexts;

public class GenericDapperContext<TFactory, TRowUpdatedEventArgs> : DapperContext
    where TFactory : DbProviderFactory
    where TRowUpdatedEventArgs : RowUpdatedEventArgs
{
#if NET35 || NET40

    public GenericDapperContext(TFactory factory, DatabaseModel model) : base(new GenericProviderFactory<TFactory, TRowUpdatedEventArgs>(factory, model))
    {
    }
#endif

    public GenericDapperContext(IConfiguration configuration, TFactory factory, DatabaseModel model) : base(new GenericProviderFactory<TFactory, TRowUpdatedEventArgs>(factory, model), configuration)
    {
    }
}