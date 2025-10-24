#if NET461
extern alias ms;
using DbType = ms::System.Data.DbType;
#else
using DbType = System.Data.DbType;
#endif
using DapperLibrary.Data.Mapping;

namespace DapperLibrary.Data.Helpers;

internal static class ParameterTypeHelper
{
    public static DbType GetParameterType(object? parameterValue)
    {
        var parameterType = default(DbType);
        if (parameterValue != null)
        {
            parameterType = DbTypeMapper.Instance.ToDbType(parameterValue.GetType());
        }

        return parameterType;
    }
}