using System;
using System.Data.Common;
using DapperLibrary.Model;
using DapperLibrary.Providers;

namespace DapperLibrary.Generic;

/// <summary>
/// Class SqlProviderFactory.
/// Implements the <see cref="ProviderFactoryBase" />
/// </summary>
/// <seealso cref="ProviderFactoryBase" />
public class GenericProviderFactory<TFactory, TRowUpdatedEventArgs> : ProviderFactoryBase 
    where TFactory: DbProviderFactory 
    where TRowUpdatedEventArgs : RowUpdatedEventArgs
{

    /// <summary>
    /// Initializes a new instance of the <see cref="GenericProviderFactory{TFactory, TRowUpdatedEventArgs}"/> class.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="model">The model.</param>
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

    /// <summary>
    /// Returns a new instance of the provider's class that implements the
    /// <see cref="T:System.Data.Common.DbDataAdapter" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbDataAdapter" />.</returns>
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

    /// <summary>
    /// Occurs when real row updated event occurs.
    /// </summary>
    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;
}