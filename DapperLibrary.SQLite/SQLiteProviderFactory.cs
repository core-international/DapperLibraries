using System;
using System.Data.Common;
using System.Data.SQLite;
using DapperLibrary.Providers;
using DapperLibrary.SQLite.DbContexts;

namespace DapperLibrary.SQLite;

public class SQLiteProviderFactory : ProviderFactoryBase
{
    public SQLiteProviderFactory() : base(SQLiteClientFactory.Instance)
    {
        DatabaseModel.BeginDelimiter = "\"";
        DatabaseModel.EndDelimiter = "\"";

        DatabaseModel.Max = "65535";

        ParameterModel.AddIndex = true;

        DatabaseModel.EndOfStatement = ";";
        DatabaseModel.ParameterPrefix = "$";
        DatabaseModel.FixedStringType = SQLiteDbType.VarChar;
        DatabaseModel.StringType = SQLiteDbType.VarChar;
        DatabaseModel.BoolType = SQLiteDbType.Bit;
        DatabaseModel.TinyIntType = SQLiteDbType.Byte;
        DatabaseModel.ShortType = SQLiteDbType.Int16;
        DatabaseModel.IntType = "INTEGER";
        DatabaseModel.LongType = SQLiteDbType.Int64;
        DatabaseModel.DecimalType = "REAL";
        DatabaseModel.SingleType = "REAL";
        DatabaseModel.DoubleType = "REAL";
        DatabaseModel.DateType = SQLiteDbType.DateTime;
        DatabaseModel.VariantType = SQLiteDbType.Binary;
        AddPrefixInParameterName = false;
        DatabaseModel.GuidType = "TEXT";

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
    }

    public override DbDataAdapter CreateDataAdapter()
    {
        var dbDataAdapter = base.CreateDataAdapter() as SQLiteDataAdapter;
        dbDataAdapter!.RowUpdated += OnRowUpdated;
        dbDataAdapter.RowUpdating += OnRowUpdating;
        return dbDataAdapter;
    }

    private void OnRowUpdating(object sender, RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatingEventArgs>? RealRowUpdating;

    private void OnRowUpdated(object sender, RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(sender, e);
    }

    protected override event EventHandler<RowUpdatedEventArgs>? RealRowUpdated;

    public void RaiseRowUpdating(RowUpdatingEventArgs e)
    {
        RealRowUpdating?.Invoke(this, e);
    }

    public void RaiseRowUpdated(RowUpdatedEventArgs e)
    {
        RealRowUpdated?.Invoke(this, e);
    }
}
