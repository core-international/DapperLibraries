using DapperLibrary.DbContexts;
using DapperLibrary.Generic.DbContexts;
using DapperLibrary.Model;
using DapperLibrary.Providers;
using System;
using System.Data.Common;

namespace DapperLibrary.Generic;

public class GenericProviderFactory<TFactory, TRowUpdatedEventArgs> : ProviderFactoryBase
    where TFactory : DbProviderFactory
    where TRowUpdatedEventArgs : RowUpdatedEventArgs
{

    public GenericProviderFactory(TFactory factory, DatabaseModel model) : base(factory)
    {
        var databaseModel = (GenericDatabaseModel)DatabaseModel;
        databaseModel.BeginDelimiter = model.BeginDelimiter;
        databaseModel.EndDelimiter = model.EndDelimiter;

        databaseModel.Max = model.Max;

        var databaseModelTypes = (GenericDatabaseModelTypes)databaseModel.Types;
        databaseModelTypes.VarBinary = model.Types.VarBinary;
        databaseModelTypes.Int16 = model.Types.Int16;
        databaseModelTypes.Decimal = model.Types.Decimal;
        databaseModelTypes.Double = model.Types.Double;
        databaseModelTypes.Single = model.Types.Single;
        databaseModelTypes.Guid = model.Types.Guid;
        databaseModelTypes.Char = model.Types.Char;
        databaseModelTypes.VarChar = model.Types.VarChar;
        databaseModelTypes.DateTime = model.Types.DateTime;
        databaseModelTypes.Int64 = model.Types.Int64;
        databaseModelTypes.Int32 = model.Types.Int32;
        databaseModelTypes.Int16 = model.Types.Int16;
        databaseModelTypes.Bool = model.Types.Bool;

        ParameterModel.ParameterPrefix = model.ParameterPrefix;
        ParameterModel.AddIndex = model.AddIndex;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new GenericDatabaseModel();
    public override DbDataAdapter CreateDataAdapter()
    {
        var dbDataAdapter = base.CreateDataAdapter();
        var eventInfo = dbDataAdapter.GetType().GetEvent("RowUpdated");

        if (eventInfo != null)
        {
            var methodInfo = GetType().GetMethod("OnRowUpdated");
            {
                var handler = Delegate.CreateDelegate(eventInfo.EventHandlerType, this, methodInfo!);
                eventInfo.AddEventHandler(dbDataAdapter, handler);
            }
        }
        eventInfo = dbDataAdapter.GetType().GetEvent("RowUpdating");

        if (eventInfo != null)
        {
            var methodInfo = GetType().GetMethod("OnRowUpdating");
            {
                var handler = Delegate.CreateDelegate(eventInfo.EventHandlerType, this, methodInfo!);
                eventInfo.AddEventHandler(dbDataAdapter, handler);
            }
        }

        return dbDataAdapter;
    }

    public void OnRowUpdated(object sender, TRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;
}