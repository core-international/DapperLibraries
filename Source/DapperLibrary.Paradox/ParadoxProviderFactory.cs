using System;
using System.Data.Common;
using DapperLibrary.Model;
using DapperLibrary.Paradox.DbContexts;
using DapperLibrary.Providers;
using Paradox.Data.ParadoxClient;

namespace DapperLibrary.Paradox;

public class ParadoxProviderFactory : ProviderFactoryBase
{

    public ParadoxProviderFactory() : base(ParadoxClientFactory.Instance)
    {
        ParameterModel.AddIndex = true;
        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new ParadoxDatabaseModel();

    public override DbDataAdapter CreateDataAdapter()
    {
        var adapter = new ParadoxDataAdapter();
        adapter.RowUpdating += OnRowUpdating;
        adapter.RowUpdated += OnRowUpdated;
        return adapter;
    }

    internal void OnRowUpdating(object sender, ParadoxRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    internal void OnRowUpdated(object sender, ParadoxRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }
}
