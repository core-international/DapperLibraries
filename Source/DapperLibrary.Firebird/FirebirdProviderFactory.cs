using System;
using System.Data.Common;
using DapperLibrary.Firebird.DbContexts;
using DapperLibrary.Model;
using DapperLibrary.Providers;
using FirebirdSql.Data.FirebirdClient;

namespace DapperLibrary.Firebird;

public class FirebirdProviderFactory : ProviderFactoryBase
{

    public FirebirdProviderFactory() : base(FirebirdClientFactory.Instance)
    {
        ParameterModel.AddIndex = true;
        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new FirebirdDatabaseModel();

    public override DbDataAdapter CreateDataAdapter()
    {
        var adapter = new FbDataAdapter();
        adapter.RowUpdating += OnRowUpdating;
        adapter.RowUpdated += OnRowUpdated;
        return adapter;
    }

    internal void OnRowUpdating(object sender, FbRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    internal void OnRowUpdated(object sender, FbRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }
}