using System;
using System.Data.Common;
using System.Data.SQLite;
using DapperLibrary.Model;
using DapperLibrary.Providers;
using DapperLibrary.SQLite.DbContexts;

namespace DapperLibrary.SQLite;

public class SQLiteProviderFactory : ProviderFactoryBase
{
    public SQLiteProviderFactory() : base(SQLiteClientFactory.Instance)
    {
        ParameterModel.AddIndex = true;
        AddPrefixInParameterName = false;
        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new SQLiteDatabaseModel();

    public override DbDataAdapter CreateDataAdapter()
    {
        var dbDataAdapter = base.CreateDataAdapter() as SQLiteDataAdapter;
        dbDataAdapter!.RowUpdated += OnRowUpdated;
        dbDataAdapter.RowUpdating += OnRowUpdating;
        return dbDataAdapter;
    }

    private void OnRowUpdating(object sender, RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    private void OnRowUpdated(object sender, RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }
}