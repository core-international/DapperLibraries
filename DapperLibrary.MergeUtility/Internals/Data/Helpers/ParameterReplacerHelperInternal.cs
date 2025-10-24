#if NET461
extern alias ms;
using DbParameter = ms::System.Data.Common.DbParameter;
#else
using DbParameter = System.Data.Common.DbParameter;
#endif
using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Helpers;

internal class ParameterReplacerHelperInternal
{
    private readonly IDapperContext _database;

    public ParameterReplacerHelperInternal(IDapperContext database)
    {
        _database = database;
    }

    public string? CreateParameters(string? commandText, out DbParameter[] databaseParameters,
        params object?[]? parameterValues)
    {
        if (parameterValues == null)
        {
            databaseParameters = new DbParameter[0];
            return commandText;
        }

        if (_database.DatabaseModel.ParameterPrefix == string.Empty)
        {
            return ParameterReplacerHelper.ReplaceAnonymousParameters(_database, commandText, 0,
                out databaseParameters, parameterValues);
        }

        return ParameterReplacerHelper.ReplaceNamedParameters(_database, commandText, 0, out databaseParameters,
            parameterValues);
    }
}