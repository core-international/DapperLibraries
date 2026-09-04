#if NET461
extern alias ms;
using DbParameter = ms::System.Data.Common.DbParameter;
#else
using DbParameter = System.Data.Common.DbParameter;
#endif
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions;

internal static class ParameterReplacerHelperInternal
{
    public static string? CreateParameters(this IDapperContext database, string? commandText, out DbParameter[] databaseParameters,
        params object?[]? parameterValues)
    {
        if (parameterValues == null)
        {
            databaseParameters = new DbParameter[0];
            return commandText;
        }

        if (database.DatabaseModel.ParameterPrefix == string.Empty)
        {
            return database.ReplaceAnonymousParameters(commandText, 0,
                out databaseParameters, parameterValues);
        }

        return database.ReplaceNamedParameters(commandText, 0, 
            out databaseParameters, parameterValues);
    }
}