using System;
using System.Data;
using System.Data.Common;
using DapperLibrary.Model;
using DapperLibrary.Providers;
using System.Linq;
#if NET35 || NET40 || NET45
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
namespace DapperLibrary.SqlServer;

/// <summary>
/// Class SqlProviderFactory.
/// Implements the <see cref="ProviderFactoryBase" />
/// </summary>
/// <seealso cref="ProviderFactoryBase" />
public class SqlProviderFactory : ProviderFactoryBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SqlProviderFactory"/> class.
    /// </summary>
    public SqlProviderFactory() : base(SqlClientFactory.Instance)
    {
        DatabaseModel.Instance.BeginDelimiter = "[";
        DatabaseModel.Instance.EndDelimiter = "]";

        DatabaseModel.Instance.Max = "MAX";

        DatabaseModel.Instance.VarBinary = $"{SqlDbType.VarBinary}({{0}})"; ;
        DatabaseModel.Instance.TinyInt = SqlDbType.TinyInt.ToString();
        DatabaseModel.Instance.DecimalType = SqlDbType.Decimal.ToString();
        DatabaseModel.Instance.DoubleType = SqlDbType.Float.ToString();
        DatabaseModel.Instance.SingleType = SqlDbType.Real.ToString();
        DatabaseModel.Instance.UniqueIdentifier = SqlDbType.UniqueIdentifier.ToString();
        DatabaseModel.Instance.VarCharType = $"{SqlDbType.NVarChar}({{0}})";
        DatabaseModel.Instance.CharType = $"{SqlDbType.NChar}({{0}})";
        DatabaseModel.Instance.TextType  = $"{SqlDbType.NVarChar}(MAX)";
        DatabaseModel.Instance.DateTimeType = SqlDbType.DateTime.ToString();
        DatabaseModel.Instance.BigIntType = SqlDbType.BigInt.ToString();
        DatabaseModel.Instance.IntType = SqlDbType.Int.ToString();
        DatabaseModel.Instance.SmallIntType = SqlDbType.SmallInt.ToString();
        DatabaseModel.Instance.BitType = SqlDbType.Bit.ToString();

        ParameterModel.Instance.ParameterPrefix = "@";
        ParameterModel.Instance.AddIndex = true;

        ParameterModel.Instance.PrepareCommandParameters = PrepareCommandParameters;
    }

    /// <summary>
    /// Returns a new instance of the provider's class that implements the
    /// <see cref="T:System.Data.Common.DbDataAdapter" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbDataAdapter" />.</returns>
    public override DbDataAdapter CreateDataAdapter()
    {
        var dbDataAdapter = base.CreateDataAdapter() as SqlDataAdapter;
        dbDataAdapter!.RowUpdated += OnRowUpdated;
        return dbDataAdapter;
    }

    /// <summary>
    /// Handles the <see cref="E:RowUpdated" /> event.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="SqlRowUpdatedEventArgs"/> instance containing the event data.</param>
    private void OnRowUpdated(object sender, SqlRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    /// <summary>
    /// Occurs when [real row updated].
    /// </summary>
    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;
}