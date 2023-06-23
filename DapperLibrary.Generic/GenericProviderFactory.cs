using System;
using System.Data.Common;
using DapperLibrary.Model;
using DapperLibrary.Providers;

namespace DapperLibrary.Generic;

public class GenericProviderFactory<TFactory, TRowUpdatedEventArgs> : ProviderFactoryBase 
    where TFactory: DbProviderFactory 
    where TRowUpdatedEventArgs : RowUpdatedEventArgs
{

    public GenericProviderFactory(TFactory factory, DatabaseModel model) : base(factory)
    {
        DatabaseModel.BeginDelimiter = model.BeginDelimiter;
        DatabaseModel.EndDelimiter = model.EndDelimiter;

        DatabaseModel.Max = model.Max;

        DatabaseModel.VarBinary = model.VarBinary;
        DatabaseModel.TinyInt = model.TinyInt;
        DatabaseModel.DecimalType = model.DecimalType;
        DatabaseModel.DoubleType = model.DoubleType;
        DatabaseModel.SingleType = model.SingleType;
        DatabaseModel.UniqueIdentifier = model.UniqueIdentifier;
        DatabaseModel.CharType = model.CharType;
        DatabaseModel.VarCharType = model.VarCharType;
        DatabaseModel.DateTimeType = model.DateTimeType;
        DatabaseModel.BigIntType = model.BigIntType;
        DatabaseModel.IntType = model.IntType;
        DatabaseModel.SmallIntType = model.SmallIntType;
        DatabaseModel.BitType = model.BitType;

        ParameterModel.ParameterPrefix = model.ParameterPrefix;
        ParameterModel.AddIndex = model.AddIndex;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override DbDataAdapter CreateDataAdapter()
    {
        var dbDataAdapter = base.CreateDataAdapter();
        var eventInfo = dbDataAdapter!.GetType().GetEvent("RowUpdated");

        if (eventInfo != null)
        {
            var methodInfo = GetType().GetMethod("OnRowUpdated");
            if (eventInfo.EventHandlerType != null)
            {
                Delegate handler = Delegate.CreateDelegate(eventInfo.EventHandlerType, this, methodInfo!);
                eventInfo.AddEventHandler(dbDataAdapter, handler);
            }
        }
        eventInfo = dbDataAdapter!.GetType().GetEvent("RowUpdating");

        if (eventInfo != null)
        {
            var methodInfo = GetType().GetMethod("OnRowUpdating");
            if (eventInfo.EventHandlerType != null)
            {
                Delegate handler = Delegate.CreateDelegate(eventInfo.EventHandlerType, this, methodInfo!);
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