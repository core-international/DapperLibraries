using DapperLibrary.DbContexts;

namespace DapperLibrary.Data;

internal class NamesHelper
{
    private readonly DapperContext _dapperContext;

    public NamesHelper(DapperContext dapperContext)
    {
        _dapperContext = dapperContext;
    }

    public string CreateParameterName(string prefix, string columnName)
    {
        return prefix == string.Empty
            ? "?"
            : (_dapperContext.Factory.AddPrefixInParameterName ? prefix : string.Empty) + columnName;
    }

}