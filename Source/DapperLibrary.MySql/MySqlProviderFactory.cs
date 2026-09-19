using System;
using System.Data.Common;
using DapperLibrary.Model;
using DapperLibrary.MySql.DbContexts;
using DapperLibrary.Providers;
using MySql.Data.MySqlClient;

namespace DapperLibrary.MySql;

public class MySqlProviderFactory : ProviderFactoryBase
{
    public MySqlProviderFactory() : base(MySqlClientFactory.Instance)
    {
        ParameterModel.AddIndex = true;
        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new MySqlDatabaseModel();

    public override DbDataAdapter CreateDataAdapter()
    {
        var adapter = new MySqlDataAdapter();
        adapter.RowUpdating += OnRowUpdating;
        adapter.RowUpdated += OnRowUpdated;
        return adapter;
    }

    internal void OnRowUpdating(object sender, MySqlRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    internal void OnRowUpdated(object sender, MySqlRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }
}