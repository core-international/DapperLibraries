using DapperLibrary.Internals.Model;

namespace DapperLibrary.Internals.Base;

internal static class CreateHelper
{
    public static string AnonymousParameter => EscapeUtility.Escape(DataBaseConstants.AnonymousParameterValue);
}