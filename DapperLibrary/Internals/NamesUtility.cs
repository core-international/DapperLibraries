using DapperLibrary.DbContexts;

namespace DapperLibrary.Internals;

internal class NamesUtility
{
    private readonly DapperContext _dapperContext;

    public NamesUtility(DapperContext dapperContext)
    {
        _dapperContext = dapperContext;
    }

    public string CreateParameterName(string prefix, string columnName)
    {
        return prefix == ""
            ? "?"
            : (_dapperContext.Factory.AddPrefixInParameterName ? prefix : "") + columnName;
    }

}