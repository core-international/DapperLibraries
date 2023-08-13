using System;
using System.Data;
using System.Data.Common;
using DapperLibrary.Providers;
using Mock.Data;

namespace DapperLibrary.Mock;

public class MockProviderFactory : ProviderFactoryBase
{
    public MockProviderFactory() : base((DbProviderFactory)MockFactory.Instance.CreateProviderFactory())
    {
        DatabaseModel.BeginDelimiter = "[";
        DatabaseModel.EndDelimiter = "]";

        DatabaseModel.Max = "MAX";

        DatabaseModel.VarBinary = $"{SqlDbType.VarBinary}({{0}})";
        DatabaseModel.TinyInt = SqlDbType.TinyInt.ToString();
        DatabaseModel.DecimalType = SqlDbType.Decimal.ToString();
        DatabaseModel.DoubleType = SqlDbType.Float.ToString();
        DatabaseModel.SingleType = SqlDbType.Real.ToString();
        DatabaseModel.UniqueIdentifier = SqlDbType.UniqueIdentifier.ToString();
        DatabaseModel.VarCharType = $"{SqlDbType.NVarChar}({{0}})";
        DatabaseModel.CharType = $"{SqlDbType.NChar}({{0}})";
        DatabaseModel.TextType  = $"{SqlDbType.NVarChar}(MAX)";
        DatabaseModel.DateTimeType = SqlDbType.DateTime.ToString();
        DatabaseModel.BigIntType = SqlDbType.BigInt.ToString();
        DatabaseModel.IntType = SqlDbType.Int.ToString();
        DatabaseModel.SmallIntType = SqlDbType.SmallInt.ToString();
        DatabaseModel.BitType = SqlDbType.Bit.ToString();

        ParameterModel.ParameterPrefix = "@";
        ParameterModel.AddIndex = true;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override DbDataAdapter CreateDataAdapter()
    {
        var dbDataAdapter = base.CreateDataAdapter() as IMockDataAdapter;
        dbDataAdapter!.RowUpdated += OnRowUpdated;
        dbDataAdapter.RowUpdating += OnRowUpdating;
        return (DbDataAdapter)dbDataAdapter;
    }

    private void OnRowUpdating(object sender, MockRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender,e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    private void OnRowUpdated(object sender, global::Mock.Data.MockRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;
        
}