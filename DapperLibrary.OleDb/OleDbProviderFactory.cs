using System;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Linq;
using DapperLibrary.Model;
using DapperLibrary.Providers;

namespace DapperLibrary.OleDb;

public class OleDbProviderFactory : ProviderFactoryBase
{

    public OleDbProviderFactory() : base(OleDbFactory.Instance)
    {
        DatabaseModel.BeginDelimiter = "[";
        DatabaseModel.EndDelimiter = "]";

        DatabaseModel.Max = string.Empty;

        DatabaseModel.VarBinary = $"{OleDbType.VarBinary}({{0}})";
        DatabaseModel.TinyInt = nameof(OleDbType.TinyInt);
        DatabaseModel.DecimalType = nameof(OleDbType.Decimal);
        DatabaseModel.DoubleType = nameof(OleDbType.Double);
        DatabaseModel.SingleType = nameof(OleDbType.Single);
        DatabaseModel.UniqueIdentifier = nameof(OleDbType.Guid);
        DatabaseModel.VarCharType = $"{OleDbType.VarChar}({{0}})";
        DatabaseModel.CharType = $"{OleDbType.Char}({{0}})";
        DatabaseModel.DateTimeType = nameof(OleDbType.Date);
        DatabaseModel.BigIntType = nameof(OleDbType.BigInt);
        DatabaseModel.IntType = nameof(OleDbType.Integer);
        DatabaseModel.SmallIntType = nameof(OleDbType.SmallInt);
        DatabaseModel.BitType = nameof(OleDbType.Boolean);

        ParameterModel.ParameterPrefix = "?";
        ParameterModel.AddIndex = false;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
        AddPrefixInParameterName = false;
    }

    public override string PrepareCommandParameters(IDatabaseModel databaseModel, IDbCommand dbCommand, string commandText, object?[] values)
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

    private void OnRowUpdated(object sender, OleDbRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;
}