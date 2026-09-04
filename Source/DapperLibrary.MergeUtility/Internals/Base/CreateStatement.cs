using DapperLibrary.Model;

namespace DapperLibrary.Base;

internal static class CreateStatement
{
    public static string AnonymousParameter => 
        EscapeUtility.Escape(DataBaseConstants.AnonymousParameterValue);
}