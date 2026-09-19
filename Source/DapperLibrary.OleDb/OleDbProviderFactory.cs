using System;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Linq;
using DapperLibrary.Model;
using DapperLibrary.OleDb.DbContexts;
using DapperLibrary.Providers;

namespace DapperLibrary.OleDb;

public class OleDbProviderFactory : ProviderFactoryBase
{

    public OleDbProviderFactory() : base(OleDbFactory.Instance)
    {
        ParameterModel.ParameterPrefix = "?";
        ParameterModel.AddIndex = false;

        ParameterModel.PrepareCommandParameters = PrepareCommandParameters;
        AddPrefixInParameterName = false;
    }

    public override string PrepareCommandParameters(IDatabaseModel databaseModel, IDbCommand dbCommand, 
        string commandText, object?[]? values)
    {
        dbCommand.CommandText = commandText;
        for (var index = 0; index < (values?.Length??0); index++)
        {
            var value = values![index];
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

    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new OleDbDatabaseModel();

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