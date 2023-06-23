using System.Data;
using DapperLibrary.Internals.Data.Mapping;

namespace DapperLibrary.Internals.Data.Helpers;

internal static class ParameterTypeHelper
{
    public static DbType GetParameterType(object parameterValue)
    {
        var parameterType = default(DbType);
        if (parameterValue != null)
        {
            parameterType = DbTypeMapper.Instance.ToDbType(parameterValue.GetType());
        }

        return parameterType;
    }
}