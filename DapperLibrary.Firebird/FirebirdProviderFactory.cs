using System;
using System.Data.Common;
using DapperLibrary.Providers;
using FirebirdSql.Data.FirebirdClient;

namespace DapperLibrary.Firebird;

public class FirebirdProviderFactory : ProviderFactoryBase
{
    public FirebirdProviderFactory() : base(FirebirdClientFactory.Instance)
    {
        // Firebird uses double quotes for identifiers
        DatabaseModel.BeginDelimiter = "\"";
        DatabaseModel.EndDelimiter = "\"";

        // Firebird type mappings
        DatabaseModel.Max = ""; // Firebird doesn’t use MAX like SQL Server

        DatabaseModel.VarBinary = "BLOB SUB_TYPE 0";
        DatabaseModel.TinyInt = "SMALLINT";  // No TINYINT in Firebird
        DatabaseModel.DecimalType = "DECIMAL";
        DatabaseModel.DoubleType = "DOUBLE PRECISION";
        DatabaseModel.SingleType = "FLOAT";
        DatabaseModel.UniqueIdentifier = "CHAR(16) CHARACTER SET OCTETS"; // For GUIDs as bytes
        DatabaseModel.VarCharType = "VARCHAR({0})";
        DatabaseModel.CharType = "CHAR({0})";
        DatabaseModel.TextType = "BLOB SUB_TYPE TEXT";
        DatabaseModel.DateTimeType = "TIMESTAMP";
        DatabaseModel.BigIntType = "BIGINT";
        DatabaseModel.IntType = "INTEGER";
        DatabaseModel.SmallIntType = "SMALLINT";
        DatabaseModel.BitType = "SMALLINT"; // Firebird lacks BIT type

        // Firebird uses @param syntax for parameters
        ParameterModel.ParameterPrefix = "@";
        ParameterModel.AddIndex = true;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override DbDataAdapter CreateDataAdapter()
    {
        var adapter = new FbDataAdapter();
        adapter.RowUpdating += OnRowUpdating;
        adapter.RowUpdated += OnRowUpdated;
        return adapter;
    }

    internal void OnRowUpdating(object sender, FbRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    internal void OnRowUpdated(object sender, FbRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }
}