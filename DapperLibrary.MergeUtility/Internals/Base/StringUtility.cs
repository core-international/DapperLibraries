using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace DapperLibrary.Base;

internal static class StringUtility
{
    public const StringComparison IgnoreCase = StringComparison.CurrentCultureIgnoreCase;

    public const StringComparison UseCase = StringComparison.CurrentCulture;

    public static string NewLine = Environment.NewLine;

    extension(string? str)
    {
        public bool Contains(IEnumerable<string>? values, StringComparison comparisonType = UseCase)
        {
            foreach (var entry in values ?? new string[0])
            {
                if (Regex.IsMatch(str ?? string.Empty, Regex.Escape(entry), ToRegEx(comparisonType)))
                {
                    return true;
                }
            }

            return false;
        }

        public string Ellipses(int length, int tail)
        {
            string result;

            if ((str ?? string.Empty).Length <= length)
            {
                result = str ?? string.Empty;
            }
            else if (length < 4)
            {
                result = "...";
            }
            else if (tail == 0)
            {
                result = str.Left(length - 3) + "...";
            }
            else if (tail < length - 3)
            {
                result = str.Left(length - (tail + 3)) + "..." + str.Right(tail);
            }
            else
            {
                result = "..." + str.Right(length - 3);
            }

            return result;
        }

        public bool GreaterThan(string? value, StringComparison comparisonType = UseCase)
        {
            if (str != null & value != null)
            {
                return comparisonType == UseCase
                    ? string.Compare(str, value, StringComparison.Ordinal) > 0
                    : string.Compare(str!.ToLower(), value!.ToLower(), StringComparison.Ordinal) > 0;
            }

            return false;
        }
    }

    public static bool GreaterThan(this StringBuilder sb, string value)
    {
        return sb.ToString().GreaterThan(value);
    }

    extension(string? str)
    {
        public bool In(IEnumerable<string> values, 
            StringComparison comparisonType = UseCase)
        {
            foreach (var entry in values)
            {
                if (entry.Equals(str, comparisonType))
                {
                    return true;
                }
            }

            return false;
        }

        public bool In(string value)
        {
            return value.IndexOf(str??string.Empty, StringComparison.Ordinal) != -1;
        }

        public string? Left(int length)
        {
            if ((str?.Length ?? 0) == 0 || length == 0)
            {
                return string.Empty;
            }

            if (length < 0 & (str?.Length??0) + length >= 0)
            {
                return str?.Substring(0, str.Length + length);
            }

            if (length > 0)
            {
                return str?.Substring(0, length <= str.Length ? length : str.Length);
            }

            return str;
        }

        public string? Mid(int startIndex, int endIndex)
        {
            str = str ?? string.Empty;
            if (startIndex < 0)
            {
                startIndex += str.Length;
            }

            if (endIndex < 0)
            {
                endIndex = str.Length + endIndex;
            }

            if (endIndex > str.Length)
            {
                endIndex = str.Length;
            }

            if (startIndex == endIndex | startIndex == str.Length)
            {
                return string.Empty;
            }

            if (startIndex > endIndex | startIndex > str.Length)
            {
                return null;
            }

            return str.Substring(startIndex, endIndex - startIndex);
        }
    }

    public static string Repeat(this string str, int length)
    {
        var result = string.Empty;

        for (var counter = 0; counter < length; counter++)
        {
            result += str;
        }

        return result;
    }

    extension(string? str)
    {
        public string Replace(string oldValue, string newValue,
            StringComparison comparisonType = UseCase)
        {
            if (oldValue.In(new[] { "\\" }))
            {
                return (str ?? string.Empty).Replace(oldValue, newValue);
            }

            var result = Regex.Replace(str ?? string.Empty, Regex.Escape(oldValue), newValue, ToRegEx(comparisonType));
            return result;
        }

        public string Right(int length)
        {
            if ((str?.Length ?? 0) == 0)
            {
                return string.Empty;
            }

            if (length < 0 & (str?.Length??0) + length >= 0)
            {
                return str?.Substring(Math.Abs(length))??string.Empty;
            }

            if (length >= 0)
            {
                return str?.Substring(str.Length - (length <= str.Length ? length : str.Length))??string.Empty;
            }

            return str??string.Empty;
        }
    }

    public static RegexOptions ToRegEx(StringComparison option)
    {
        switch (option)
        {
            case StringComparison.CurrentCultureIgnoreCase:
            case StringComparison.InvariantCultureIgnoreCase:
            case StringComparison.OrdinalIgnoreCase:
                return RegexOptions.IgnoreCase;

            default:
                return RegexOptions.None;
        }
    }
}