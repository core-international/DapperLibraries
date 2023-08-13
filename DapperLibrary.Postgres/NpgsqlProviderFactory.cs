using System;
using System.Data.Common;
using DapperLibrary.Providers;
using Npgsql;
using NpgsqlTypes;

namespace DapperLibrary.Postgres;

public class NpgsqlProviderFactory : ProviderFactoryBase
{
    public NpgsqlProviderFactory() : base(NpgsqlFactory.Instance)
    {
        DatabaseModel.BeginDelimiter = "[";
        DatabaseModel.EndDelimiter = "]";

        DatabaseModel.Max = "65535";

        DatabaseModel.VarBinary = $"{NpgsqlDbType.Bytea}";
        DatabaseModel.TinyInt = nameof(NpgsqlDbType.Smallint); 
        DatabaseModel.DecimalType = nameof(NpgsqlDbType.Numeric);
        DatabaseModel.DoubleType = nameof(NpgsqlDbType.Double);
        DatabaseModel.SingleType = nameof(NpgsqlDbType.Real);
        DatabaseModel.UniqueIdentifier = nameof(NpgsqlDbType.Uuid);
        DatabaseModel.VarCharType = $"{NpgsqlDbType.Varchar}({{0}})";
        DatabaseModel.CharType = $"{NpgsqlDbType.Char}({{0}})";
        DatabaseModel.TextType = nameof(NpgsqlDbType.Text);
        DatabaseModel.DateTimeType = nameof(NpgsqlDbType.Timestamp);
        DatabaseModel.BigIntType = nameof(NpgsqlDbType.Bigint);
        DatabaseModel.IntType = nameof(NpgsqlDbType.Integer);
        DatabaseModel.SmallIntType = nameof(NpgsqlDbType.Smallint);
        DatabaseModel.BitType = nameof(NpgsqlDbType.Boolean);

        ParameterModel.ParameterPrefix = "@";
        ParameterModel.AddIndex = true;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override DbDataAdapter CreateDataAdapter()
    {
        var dbDataAdapter = (base.CreateDataAdapter() as NpgsqlDataAdapter)!;
        dbDataAdapter.RowUpdated += OnRowUpdated;
        dbDataAdapter.RowUpdating += OnRowUpdating;
        return dbDataAdapter;
    }

    internal void OnRowUpdating(object sender, NpgsqlRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender,e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    internal void OnRowUpdated(object sender, NpgsqlRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }

}