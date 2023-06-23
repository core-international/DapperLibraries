using System.Data.Common;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Internals.Data.Helpers;

internal class ParameterReplacerHelperInternal
{
    private readonly DapperContext _database;

    public ParameterReplacerHelperInternal(DapperContext database)
    {
        _database = database;
    }

    public string CreateParameters(string commandText, out DbParameter[] databaseParameters,
        params object[] parameterValues)
    {
        if (parameterValues == null)
        {
            databaseParameters = new DbParameter[0];
            return commandText;
        }

        if (_database.DatabaseModel.ParameterPrefix == "")
        {
            return ParameterReplacerHelper.ReplaceAnonymousParameters(_database, commandText, 0,
                out databaseParameters, parameterValues);
        }

        return ParameterReplacerHelper.ReplaceNamedParameters(_database, commandText, 0, out databaseParameters,
            parameterValues);
    }
}