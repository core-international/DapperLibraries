using System;
using System.Data.Common;
using Access.Data.AccessClient;
using DapperLibrary.Access.DbContexts;
using DapperLibrary.Model;
using DapperLibrary.Providers;

namespace DapperLibrary.Access;

public class AccessProviderFactory : ProviderFactoryBase
{

    public AccessProviderFactory() : base(AccessClientFactory.Instance)
    {
        ParameterModel.AddIndex = true;
        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new AccessDatabaseModel();

    public override DbDataAdapter CreateDataAdapter()
    {
        var adapter = new AccessDataAdapter();
        adapter.RowUpdating += OnRowUpdating;
        adapter.RowUpdated += OnRowUpdated;
        return adapter;
    }

    internal void OnRowUpdating(object sender, AccessRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    internal void OnRowUpdated(object sender, AccessRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }
}
