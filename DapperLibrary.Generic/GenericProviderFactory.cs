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
        DatabaseModel.Instance.BeginDelimiter = model.BeginDelimiter;
        DatabaseModel.Instance.EndDelimiter = model.EndDelimiter;

        DatabaseModel.Instance.Max = model.Max;

        DatabaseModel.Instance.VarBinary = model.VarBinary;
        DatabaseModel.Instance.TinyInt = model.TinyInt;
        DatabaseModel.Instance.DecimalType = model.DecimalType;
        DatabaseModel.Instance.DoubleType = model.DoubleType;
        DatabaseModel.Instance.SingleType = model.SingleType;
        DatabaseModel.Instance.UniqueIdentifier = model.UniqueIdentifier;
        DatabaseModel.Instance.CharType = model.CharType;
        DatabaseModel.Instance.VarCharType = model.VarCharType;
        DatabaseModel.Instance.DateTimeType = model.DateTimeType;
        DatabaseModel.Instance.BigIntType = model.BigIntType;
        DatabaseModel.Instance.IntType = model.IntType;
        DatabaseModel.Instance.SmallIntType = model.SmallIntType;
        DatabaseModel.Instance.BitType = model.BitType;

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
}