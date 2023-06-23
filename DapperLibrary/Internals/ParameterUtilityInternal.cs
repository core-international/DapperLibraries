using System.Data;
using System;
using System.Data.Common;
using System.Diagnostics;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces;
using DapperLibrary.Model;

namespace DapperLibrary.Internals;

internal class ParameterUtilityInternal : IParameterUtility
{
    private readonly DapperContext _dapperContext;
    private readonly IProviderFactory _factory;

    public ParameterUtilityInternal(DapperContext dapperContext, IProviderFactory factory)
    {
        _dapperContext = dapperContext;
        _factory = factory;
    }

    public DbParameter GetParameter(string name, object value)
    {
        var dbParameter = _factory.CreateParameter();
        dbParameter.Value = value;

        dbParameter.ParameterName = GetParameterName(name);
        return dbParameter;
    }

    public DbParameter? GetParameter(string columnName, DbType parameterType, object? parameterValue)
    {
        return GetParameter("", columnName, parameterType, parameterValue);
    }

    public DbParameter? GetParameter(string prefix, string columnName, DbType parameterType,
        object? parameterValue)
    {
        DbProviderFactory dbProviderFactory = _factory.ClientFactory;
        var returnValue = dbProviderFactory.CreateParameter();
        Debug.Assert(returnValue != null, "returnValue != null");
        if (returnValue != null)
        {
            returnValue.ParameterName = new NamesUtility(_dapperContext).CreateParameterName(prefix, columnName);
            returnValue.DbType = parameterType;
            returnValue.SourceColumn = columnName;
            parameterValue ??= DBNull.Value;

            returnValue.Value = parameterValue;
            return returnValue;
        }

        return null;
    }

    public string GetParameterName(string name)
    {
        string parameterName;
        if (_factory.ProviderType.Namespace!.EndsWith(StandardProviders.OleDb) ||
            _factory.ProviderType.Namespace.EndsWith(StandardProviders.Odbc))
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