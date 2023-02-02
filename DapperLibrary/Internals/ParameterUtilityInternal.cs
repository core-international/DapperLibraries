using System.Data.Common;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;

namespace DapperLibrary.Internals;

internal class ParameterUtilityInternal : IParameterUtility
{
    private readonly IProviderFactory _factory;

    public ParameterUtilityInternal(IProviderFactory factory)
    {
        _factory = factory;
    }

    public DbParameter GetParameter(string name, object value)
    {
        var dbParameter = _factory.CreateParameter();
        dbParameter.Value = value;

        dbParameter.ParameterName = GetParameterName(name);
        return dbParameter;
    }

    public string GetParameterName(string name)
    {
        string parameterName;
        if (_factory.ProfiderType.Namespace!.EndsWith(StandardProviders.OleDb) ||
            _factory.ProfiderType.Namespace.EndsWith(StandardProviders.Odbc))
        {
            parameterName = "?";
        }
        else
        {
            parameterName = $"{_factory.DatabaseModel.ParameterPrefix}{name}";
        }

        return parameterName;
    }
}