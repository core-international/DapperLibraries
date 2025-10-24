using System;
using System.Data;
using System.Data.Common;
using DapperLibrary.Providers;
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
        var dbDataAdapter = (base.CreateDataAdapter() as SqlDataAdapter)!;
        dbDataAdapter.RowUpdated += OnRowUpdated;
        dbDataAdapter.RowUpdating += OnRowUpdating;
        return dbDataAdapter;
    }

    internal void OnRowUpdating(object sender, SqlRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender,e);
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