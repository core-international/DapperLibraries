using System;
using System.Data.Common;
using DapperLibrary.Model;
using DapperLibrary.Postgres.DbContexts;
using DapperLibrary.Providers;
using Npgsql;

namespace DapperLibrary.Postgres;

public class NpgsqlProviderFactory : ProviderFactoryBase
{
    public NpgsqlProviderFactory() : base(NpgsqlFactory.Instance)
    {
        ParameterModel.ParameterPrefix = "@";
        ParameterModel.AddIndex = true;
        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new PostgresDatabaseModel();

    public override DbDataAdapter CreateDataAdapter()
    {
        var dbDataAdapter = (base.CreateDataAdapter() as NpgsqlDataAdapter)!;
        dbDataAdapter.RowUpdated += OnRowUpdated;
        dbDataAdapter.RowUpdating += OnRowUpdating;
        return dbDataAdapter;
    }

    internal void OnRowUpdating(object sender, NpgsqlRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender,e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    internal void OnRowUpdated(object sender, NpgsqlRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }

}