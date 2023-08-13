using System.Data.Common;
using DapperLibrary.Providers;

namespace DapperLibrary.Test.Internals;

internal class TestProviderFactory : ProviderFactoryBase
{
    public TestProviderFactory(DbProviderFactory clientFactory) : base(clientFactory)
    {
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;
    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;
}