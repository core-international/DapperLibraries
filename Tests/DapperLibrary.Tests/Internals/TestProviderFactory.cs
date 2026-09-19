#pragma warning disable CS0067

using System.Data.Common;
using DapperLibrary.Model;
using DapperLibrary.Providers;

namespace DapperLibrary.Tests.Internals;

internal class TestProviderFactory : ProviderFactoryBase
{
    public TestProviderFactory(DbProviderFactory clientFactory) : base(clientFactory)
    {
    }

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new TestDatabaseModel();
    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;
    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;
}