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
        DelimiterModel.Instance.BeginDelimiter = "[";
        DelimiterModel.Instance.EndDelimiter = "]";

        DbTypesModel.Instance.DecimalType = SqlDbType.Decimal.ToString();
        DbTypesModel.Instance.DoubleType = SqlDbType.Float.ToString();
        DbTypesModel.Instance.SingleType = SqlDbType.Real.ToString();
        DbTypesModel.Instance.VarCharType = $"{SqlDbType.NVarChar}({{0}})";
        DbTypesModel.Instance.DateTimeType = SqlDbType.DateTime.ToString();
        DbTypesModel.Instance.BigIntType = SqlDbType.BigInt.ToString();
        DbTypesModel.Instance.IntType = SqlDbType.Int.ToString();
        DbTypesModel.Instance.SmallIntType = SqlDbType.SmallInt.ToString();
        DbTypesModel.Instance.BitType = SqlDbType.Bit.ToString();

        ParameterModel.Instance.ParameterPrefix = "@";

        ParameterModel.Instance.PrepareCommandParameters = PrepareCommandParameters;
    }

    /// <summary>
    /// Prepares the command parameters.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.String.</returns>
    public override string PrepareCommandParameters(IDbCommand dbCommand, string commandText, object[] values)
    {
        dbCommand.CommandText = commandText;
        for (var index = 0; index < values.Length; index++)
        {
            var value = values[index];
            var dbDataParameter = dbCommand.CreateParameter();
            dbDataParameter.ParameterName = $"{ParameterModel.Instance.ParameterPrefix}Par{index}";
            dbDataParameter.Value = value;
            dbCommand.Parameters.Add(dbDataParameter);
        }

        dbCommand.CommandText = string.Format(dbCommand.CommandText,
            dbCommand.Parameters.Cast<DbParameter>().Select(p => (object)p.ParameterName).ToArray());
        return dbCommand.CommandText;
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