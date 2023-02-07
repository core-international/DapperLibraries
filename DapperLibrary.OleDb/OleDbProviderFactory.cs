using System;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Linq;
using DapperLibrary.Providers;

namespace DapperLibrary.OleDb;

/// <summary>
/// Class SqlProviderFactory.
/// Implements the <see cref="ProviderFactoryBase" />
/// </summary>
/// <seealso cref="ProviderFactoryBase" />
public class OleDbProviderFactory : ProviderFactoryBase
{

    /// <summary>
    /// Initializes a new instance of the <see cref="OleDbProviderFactory"/> class.
    /// </summary>
    public OleDbProviderFactory() : base(OleDbFactory.Instance)
    {
        DatabaseModel.BeginDelimiter = "[";
        DatabaseModel.EndDelimiter = "]";

        DatabaseModel.Max = string.Empty;

        DatabaseModel.VarBinary = $"{OleDbType.VarBinary}({{0}})";
        DatabaseModel.TinyInt = OleDbType.TinyInt.ToString();
        DatabaseModel.DecimalType = OleDbType.Decimal.ToString();
        DatabaseModel.DoubleType = OleDbType.Double.ToString();
        DatabaseModel.SingleType = OleDbType.Single.ToString();
        DatabaseModel.UniqueIdentifier = OleDbType.Guid.ToString();
        DatabaseModel.VarCharType = $"{OleDbType.VarChar}({{0}})";
        DatabaseModel.CharType = $"{OleDbType.Char}({{0}})";
        DatabaseModel.DateTimeType = OleDbType.Date.ToString();
        DatabaseModel.BigIntType = OleDbType.BigInt.ToString();
        DatabaseModel.IntType = OleDbType.Integer.ToString();
        DatabaseModel.SmallIntType = OleDbType.SmallInt.ToString();
        DatabaseModel.BitType = OleDbType.Boolean.ToString();

        ParameterModel.ParameterPrefix = "?";
        ParameterModel.AddIndex = false;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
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
            var s = ParameterModel.AddIndex ? "Par" + index : string.Empty;
            dbDataParameter.ParameterName = $"{ParameterModel.ParameterPrefix}{s}";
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
        var dbDataAdapter = base.CreateDataAdapter() as OleDbDataAdapter;
        dbDataAdapter!.RowUpdated += OnRowUpdated;
        dbDataAdapter.RowUpdating += OnRowUpdating;
        return dbDataAdapter;
    }

    private void OnRowUpdating(object sender, OleDbRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    /// <summary>
    /// Handles the <see cref="E:RowUpdated" /> event.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="OleDbRowUpdatedEventArgs"/> instance containing the event data.</param>
    private void OnRowUpdated(object sender, OleDbRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    /// <summary>
    /// Occurs when [real row updated].
    /// </summary>
    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;
}