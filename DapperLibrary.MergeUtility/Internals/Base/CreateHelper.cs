using DapperLibrary.Model;

namespace DapperLibrary.Base;

internal static class CreateHelper
{
    public static string AnonymousParameter => EscapeUtility.Escape(DataBaseConstants.AnonymousParameterValue);
}