using DapperLibrary.Mock.DbContexts;
using DapperLibrary.Model;
using DapperLibrary.Providers;
using Mock.Data;
using System;
using System.Data.Common;
using System.Runtime.ConstrainedExecution;

namespace DapperLibrary.Mock;

public class MockProviderFactory : ProviderFactoryBase
{
    public MockProviderFactory() : base((DbProviderFactory)MockFactory.Instance.CreateProviderFactory())
    {
        ParameterModel.ParameterPrefix = "@";
        ParameterModel.AddIndex = true;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new MockDatabaseModel();

    public override DbDataAdapter CreateDataAdapter()
    {
        var dbDataAdapter = base.CreateDataAdapter() as IMockDataAdapter;
        dbDataAdapter!.RowUpdated += OnRowUpdated;
        dbDataAdapter.RowUpdating += OnRowUpdating;
        return (DbDataAdapter)dbDataAdapter;
    }

    private void OnRowUpdating(object sender, MockRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    private void OnRowUpdated(object sender, MockRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

}