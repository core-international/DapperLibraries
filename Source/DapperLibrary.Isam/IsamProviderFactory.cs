using System;
using System.Data.Common;
using DapperLibrary.Isam.DbContexts;
using DapperLibrary.Model;
using DapperLibrary.Providers;
using Isam.Data.IsamClient;

namespace DapperLibrary.Isam;

public class IsamProviderFactory : ProviderFactoryBase
{

    public IsamProviderFactory() : base(IsamClientFactory.Instance)
    {
        ParameterModel.AddIndex = true;
        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new IsamDatabaseModel();

    public override DbDataAdapter CreateDataAdapter()
    {
        var adapter = new IsamDataAdapter();
        adapter.RowUpdating += OnRowUpdating;
        adapter.RowUpdated += OnRowUpdated;
        return adapter;
    }

    internal void OnRowUpdating(object sender, IsamRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    internal void OnRowUpdated(object sender, IsamRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }
}
