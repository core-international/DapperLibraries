using System.Data;
using System.Data.Common;

namespace DapperLibrary.Interfaces;

public interface IParameterUtility
{
    DbParameter GetParameter(string name, object value);

    DbParameter? GetParameter(string columnName, DbType parameterType, object? parameterValue);

    DbParameter? GetParameter(string prefix, string columnName, DbType parameterType, object? parameterValue);

    string GetParameterName(string name);
}