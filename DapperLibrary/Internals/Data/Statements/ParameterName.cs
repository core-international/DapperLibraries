using DapperLibrary.DbContexts;

namespace DapperLibrary.Data.Statements;

internal class ParameterName
{
    private readonly IDapperContext _dapperContext;

    public ParameterName(IDapperContext dapperContext)
    {
        _dapperContext = dapperContext;
    }

    public string CreateParameterName(string prefix, string columnName)
    {
        return prefix == string.Empty
            ? "?"
            : (((DapperContext)_dapperContext).Factory.AddPrefixInParameterName ? prefix : string.Empty) + columnName;
    }

}