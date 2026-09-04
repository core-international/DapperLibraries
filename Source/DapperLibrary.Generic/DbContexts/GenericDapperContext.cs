using System.Data.Common;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Configuration;

namespace DapperLibrary.Generic.DbContexts;

public class GenericDapperContext<TFactory, TRowUpdatedEventArgs> : DapperContext
    where TFactory : DbProviderFactory
    where TRowUpdatedEventArgs : RowUpdatedEventArgs
{
#if NET35 || NET40

    public GenericDapperContext(TFactory factory, DatabaseModel model) : 
        base(new GenericProviderFactory<TFactory, TRowUpdatedEventArgs>(factory, model), new DapperConfigurationManager(null))
    {
    }
#endif

    public GenericDapperContext(IConfiguration configuration, TFactory factory, DatabaseModel model) : 
        base(new GenericProviderFactory<TFactory, TRowUpdatedEventArgs>(factory, model), configuration, new DapperConfigurationManager(null))
    {
    }
}