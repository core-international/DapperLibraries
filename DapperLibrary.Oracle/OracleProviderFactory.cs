using System;
using System.Data.Common;
using DapperLibrary.Providers;
using Oracle.ManagedDataAccess.Client;

namespace DapperLibrary.Oracle;

public class OracleProviderFactory : ProviderFactoryBase
{
    public OracleProviderFactory() : base(OracleClientFactory.Instance)
    {
        // Oracle uses double quotes for identifiers
        DatabaseModel.BeginDelimiter = "\"";
        DatabaseModel.EndDelimiter = "\"";

        // Oracle type mappings
        DatabaseModel.Max = "MAX";

        DatabaseModel.VarBinary = "RAW({0})";
        DatabaseModel.TinyInt = "NUMBER(3)";
        DatabaseModel.DecimalType = "NUMBER";
        DatabaseModel.DoubleType = "BINARY_DOUBLE";
        DatabaseModel.SingleType = "BINARY_FLOAT";
        DatabaseModel.UniqueIdentifier = "RAW(16)"; // for GUIDs as bytes
        DatabaseModel.VarCharType = "VARCHAR2({0})";
        DatabaseModel.CharType = "CHAR({0})";
        DatabaseModel.TextType = "CLOB";
        DatabaseModel.DateTimeType = "DATE";
        DatabaseModel.BigIntType = "NUMBER(19)";
        DatabaseModel.IntType = "NUMBER(10)";
        DatabaseModel.SmallIntType = "NUMBER(5)";
        DatabaseModel.BitType = "NUMBER(1)";

        // Oracle uses ":" for parameters
        ParameterModel.ParameterPrefix = ":";
        ParameterModel.AddIndex = true;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override DbDataAdapter CreateDataAdapter()
    {
        var adapter = new OracleDataAdapter();
        adapter.RowUpdating += OnRowUpdating;
        adapter.RowUpdated += OnRowUpdated;
        return adapter;
    }

    internal void OnRowUpdating(object sender, OracleRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    internal void OnRowUpdated(object sender, OracleRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }
}