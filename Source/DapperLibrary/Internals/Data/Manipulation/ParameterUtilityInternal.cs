using System;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using DapperLibrary.Data.Statements;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Data;

namespace DapperLibrary.Data.Manipulation;

internal class ParameterUtilityInternal : IParameterUtility
{
    private readonly DapperContext _dapperContext;

    public ParameterUtilityInternal(DapperContext dapperContext)
    {
        _dapperContext = dapperContext;
    }

    public DbParameter GetParameter(string name, object value)
    {
        var dbParameter = _dapperContext.Factory.CreateParameter();
        dbParameter.Value = value;

        dbParameter.ParameterName = GetParameterName(name);
        return dbParameter;
    }

    public DbParameter? GetParameter(string columnName, DbType parameterType, object? parameterValue)
    {
        return GetParameter(_dapperContext.DatabaseModel.ParameterPrefix, columnName, parameterType, parameterValue);
    }

    public DbParameter? GetParameter(string prefix, string columnName, DbType parameterType,
        object? parameterValue)
    {
        var dbProviderFactory = _dapperContext.Factory.ClientFactory;
        var returnValue = dbProviderFactory.CreateParameter();
        Debug.Assert(returnValue != null, "returnValue != null");
        if (returnValue != null)
        {
            returnValue.ParameterName = 
                new ParameterName(_dapperContext).CreateParameterName(prefix, columnName);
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
        if (_dapperContext.Factory.ProviderTypeNamespace.EndsWith(StandardProviders.OleDb) ||
            _dapperContext.Factory.ProviderTypeNamespace.EndsWith(StandardProviders.Odbc))
        {
            parameterName = "?";
        }
        else
        {
            parameterName = $"{_dapperContext.DatabaseModel.ParameterPrefix}{name}";
        }

        return parameterName;
    }
}