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
        DatabaseModel.BeginDelimiter = "[";
        DatabaseModel.EndDelimiter = "]";

        DatabaseModel.Max = "MAX";

        DatabaseModel.VarBinary = $"{SqlDbType.VarBinary}({{0}})"; ;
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

    /// <summary>
    /// Returns a new instance of the provider's class that implements the
    /// <see cref="T:System.Data.Common.DbDataAdapter" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbDataAdapter" />.</returns>
    public override DbDataAdapter CreateDataAdapter()
    {
        var dbDataAdapter = base.CreateDataAdapter() as SqlDataAdapter;
        dbDataAdapter!.RowUpdated += OnRowUpdated;
        dbDataAdapter.RowUpdating += OnRowUpdating;
        return dbDataAdapter;
    }

    private void OnRowUpdating(object sender, SqlRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender,e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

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