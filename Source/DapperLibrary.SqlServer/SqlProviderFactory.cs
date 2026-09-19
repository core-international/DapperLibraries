using System;
using System.Data.Common;
using DapperLibrary.Model;
using DapperLibrary.Providers;
using DapperLibrary.SqlServer.DbContexts;
#if NET35 || NET40 || NET45 || NET461
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif

namespace DapperLibrary.SqlServer;

public class SqlProviderFactory : ProviderFactoryBase
{
    public SqlProviderFactory() : base(SqlClientFactory.Instance)
    {
        ParameterModel.AddIndex = true;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new SqlDatabaseModel();

    public override DbDataAdapter CreateDataAdapter()
    {
        var dbDataAdapter = (base.CreateDataAdapter() as SqlDataAdapter)!;
        dbDataAdapter.RowUpdated += OnRowUpdated;
        dbDataAdapter.RowUpdating += OnRowUpdating;
        return dbDataAdapter;
    }

    internal void OnRowUpdating(object sender, SqlRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    internal void OnRowUpdated(object sender, SqlRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }

}