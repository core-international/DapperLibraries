using System;
using System.Data.Common;
using DapperLibrary.Model;
using DapperLibrary.Oracle.DbContexts;
using DapperLibrary.Providers;
using Oracle.ManagedDataAccess.Client;

namespace DapperLibrary.Oracle;

public class OracleProviderFactory : ProviderFactoryBase
{
    public OracleProviderFactory() : base(OracleClientFactory.Instance)
    {
        // Parameter model configuration
        ParameterModel.ParameterPrefix = ":";
        ParameterModel.AddIndex = true;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new OracleDatabaseModel();

    public override DbDataAdapter CreateDataAdapter()
    {
        var adapter = new OracleDataAdapter();
        adapter.RowUpdating += OnRowUpdating;
        adapter.RowUpdated += OnRowUpdated;
        return adapter;
    }

    internal void OnRowUpdating(object sender, OracleRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    internal void OnRowUpdated(object sender, OracleRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }
}