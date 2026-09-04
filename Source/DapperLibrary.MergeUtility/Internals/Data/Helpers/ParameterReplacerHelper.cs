using DapperLibrary.Base;
namespace DapperLibrary.Data.Helpers;

internal static class ParameterReplacerHelper
{
    public static string GetAsParameterIndex(int index)
    {
        return $"{{{index}}}";
    }

    public static string? ReplaceAnonymousParameters(string? sqlPart, ref int offset)
    {
        offset--;
        var indexOf = ParameterIndex.GetFromCommandText(sqlPart,
            CreateConstants.AnonymousParameter);
        while (indexOf >= 0)
        {
            offset++;
            sqlPart = EscapeUtility.ReplaceParameterInCommandText(sqlPart,
                CreateConstants.AnonymousParameter, EscapeUtility.Escape(offset.ToString()), 
                false);
            indexOf = ParameterIndex.GetFromCommandText(sqlPart, CreateConstants.AnonymousParameter);
        }

        offset++;
        return sqlPart;
    }

    public static string? ReplaceToNoOffsetParameters(string? sqlPart, int offset)
    {
        var i = 0;
        var parameter = EscapeUtility.Escape(offset.ToString());
        var indexOf = ParameterIndex.GetFromCommandText(sqlPart, parameter);
        while (indexOf >= 0)
        {
            if (EscapeUtility.Escape(offset.ToString()) == EscapeUtility.Escape(i.ToString()))
            {
                break;
            }

            sqlPart = EscapeUtility.ReplaceParameterInCommandText(sqlPart,
                EscapeUtility.Escape(offset.ToString()), EscapeUtility.Escape(i.ToString()), false);
            var parameter1 = EscapeUtility.Escape(offset.ToString());
            indexOf = ParameterIndex.GetFromCommandText(sqlPart, parameter1);
            if (indexOf < 0)
            {
                offset++;
                i++;
                var parameter2 = EscapeUtility.Escape(offset.ToString());
                indexOf = ParameterIndex.GetFromCommandText(sqlPart, parameter2);
            }
        }

        return sqlPart;
    }

    public static string? ReplaceToOffsetParameters(string? sqlPart, int offset)
    {
        var i = 0;
        var parameter = EscapeUtility.Escape(i.ToString());
        var indexOf = ParameterIndex.GetFromCommandText(sqlPart, parameter);
        while (indexOf >= 0)
        {
            sqlPart = EscapeUtility.ReplaceParameterInCommandText(sqlPart,
                EscapeUtility.Escape(i.ToString()), EscapeUtility.Escape(offset.ToString()), 
                false);
            var parameter1 = EscapeUtility.Escape(i.ToString());
            indexOf = ParameterIndex.GetFromCommandText(sqlPart, parameter1);
            if (indexOf < 0)
            {
                offset++;
                i++;
                var parameter2 = EscapeUtility.Escape(i.ToString());
                indexOf = ParameterIndex.GetFromCommandText(sqlPart, parameter2);
            }
        }

        return sqlPart;
    }
}