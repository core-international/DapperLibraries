using System.Data.Common;

namespace DapperLibrary.Internals.DataAccess
{
    internal class ParameterNamesUtility
    {
        public static string[] GetParameterNamesFromParameters(DbParameter[] parameters, int initialOffset)
        {
            var returnValue = new string[parameters.Length - initialOffset];
            for (var i = initialOffset; i < parameters.Length; i++)
            {
                returnValue[i - initialOffset] = parameters[i].ParameterName;
            }

            return returnValue;
        }
    }
}