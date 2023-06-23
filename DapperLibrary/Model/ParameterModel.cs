using System;
using System.Data;
using System.Data.Common;
using System.Linq;

namespace DapperLibrary.Model;

public class ParameterModel
{
    private Func<IDbCommand, string, object[], string>? _prepareCommandParameters;

    internal ParameterModel()
    {
    }

    public string ParameterPrefix { get; set; } = "@";

    public bool AddIndex { get; set; } = true;

    public Func<IDbCommand, string, object[], string> PrepareCommandParameters
    {
        get => _prepareCommandParameters ??= DefaultPrepareCommandParameters;
        set => _prepareCommandParameters = value;
    }

    public string DefaultPrepareCommandParameters(IDbCommand dbCommand, string commandText, object[] values)
    {
        dbCommand.CommandText = commandText;
        for (var index = 0; index < (values?.Length ?? 0); index++)
        {
            var value = values![index];
            var dbDataParameter = dbCommand.CreateParameter();
            dbDataParameter.ParameterName = $"{ParameterPrefix}Par{index}";
            dbDataParameter.Value = value;
            dbCommand.Parameters.Add(dbDataParameter);
        }

        dbCommand.CommandText = string.Format(dbCommand.CommandText,
            dbCommand.Parameters.Cast<DbParameter>().Select(p => (object)p.ParameterName).ToArray());
        return dbCommand.CommandText;
    }
}