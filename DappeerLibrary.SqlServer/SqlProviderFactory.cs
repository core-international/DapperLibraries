using System;
using System.Data.Common;
using DapperLibrary.Model;
using DapperLibrary.Providers;
#if NET35 || NET45
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
namespace DappeerLibrary.SqlServer;

public class SqlProviderFactory : ProviderFactoryBase
{
    public SqlProviderFactory() : base(SqlClientFactory.Instance)
    {
        DelimiterModel.Instance.BeginDelimiter = "[";
        DelimiterModel.Instance.EndDelimiter = "]";

        DbTypesModel.Instance.DecimalType = "decimal(18, 6)";
        DbTypesModel.Instance.DoubleType = "double";
        DbTypesModel.Instance.SingleType = $" {"single"}";
        DbTypesModel.Instance.VarCharType = "nvarchar({0})";
        DbTypesModel.Instance.DateTimeType = "datetime";
        DbTypesModel.Instance.BigIntType = "bigint";
        DbTypesModel.Instance.IntType = "int";
        DbTypesModel.Instance.SmallIntType = "smallint";
        DbTypesModel.Instance.BitType = "bit";

        ParameterModel.Instance.ParameterPrefix = "@";
    }

    public override DbDataAdapter CreateDataAdapter()
    {
        var dbDataAdapter = base.CreateDataAdapter() as SqlDataAdapter;
        dbDataAdapter!.RowUpdated += OnRowUpdated;
        return dbDataAdapter;
    }

    private void OnRowUpdated(object sender, SqlRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;
}