using System;
using System.Data.Common;
using DapperLibrary.Providers;
using MySql.Data.MySqlClient;

namespace DapperLibrary.MySql;

public class MySqlProviderFactory : ProviderFactoryBase
{
    public MySqlProviderFactory() : base(MySqlClientFactory.Instance)
    {
        // MySQL uses backticks (`) for identifiers
        DatabaseModel.BeginDelimiter = "`";
        DatabaseModel.EndDelimiter = "`";

        // MySQL-specific type mappings
        DatabaseModel.Max = "MAX";

        DatabaseModel.VarBinary = "VARBINARY({0})";
        DatabaseModel.TinyInt = "TINYINT";
        DatabaseModel.DecimalType = "DECIMAL";
        DatabaseModel.DoubleType = "DOUBLE";
        DatabaseModel.SingleType = "FLOAT";
        DatabaseModel.UniqueIdentifier = "CHAR(36)"; // MySQL has no GUID type
        DatabaseModel.VarCharType = "VARCHAR({0})";
        DatabaseModel.CharType = "CHAR({0})";
        DatabaseModel.TextType = "TEXT";
        DatabaseModel.DateTimeType = "DATETIME";
        DatabaseModel.BigIntType = "BIGINT";
        DatabaseModel.IntType = "INT";
        DatabaseModel.SmallIntType = "SMALLINT";
        DatabaseModel.BitType = "BIT";

        // MySQL uses @paramName syntax for parameters
        ParameterModel.ParameterPrefix = "@";
        ParameterModel.AddIndex = true;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override DbDataAdapter CreateDataAdapter()
    {
        var adapter = new MySqlDataAdapter();
        adapter.RowUpdating += OnRowUpdating;
        adapter.RowUpdated += OnRowUpdated;
        return adapter;
    }

    internal void OnRowUpdating(object sender, MySqlRowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    internal void OnRowUpdated(object sender, MySqlRowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }
}