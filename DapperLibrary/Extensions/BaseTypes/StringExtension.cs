using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions.BaseTypes;

/// <summary>
///     StringExtension class.
/// </summary>
public static class StringExtension
{
    /// <summary>
    ///     Cleans the column name removing spaces.
    /// </summary>
    /// <param name="argColumnName">Name of the argument column.</param>
    /// <returns>System.String.</returns>
    public static string CleanColumnNameRemovingSpaces(this string argColumnName)
    {
        return argColumnName.Replace(" ", "");
    }

    /// <summary>
    ///     Encloses the in identifiers.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns>System.String.</returns>
    public static string EncloseInIdentifiers(this string? name)
    {
        if (name != null && !name.StartsWith(DelimiterModel.Instance.BeginDelimiter))
        {
            name = $"{DelimiterModel.Instance.BeginDelimiter}{name}";
        }

        if (name != null && !name.EndsWith(DelimiterModel.Instance.EndDelimiter))
        {
            name = $"{name}{DelimiterModel.Instance.EndDelimiter}";
        }

        return name ?? string.Empty;
    }

    /// <summary>
    ///     Replaces the non alphabetic.
    /// </summary>
    /// <param name="str">The string.</param>
    /// <returns>System.String.</returns>
    public static string ReplaceNonAlphabetic(this string str)
    {
        var arr = str.ToCharArray();

        arr = Array.FindAll(arr, char.IsLetter);
        return new string(arr);
    }

    /// <summary>
    ///     Replaces the non alpha numeric.
    /// </summary>
    /// <param name="str">The string.</param>
    /// <returns>System.String.</returns>
    public static string ReplaceNonAlphaNumeric(this string str)
    {
        var arr = str.ToCharArray();

        arr = Array.FindAll(arr, char.IsLetterOrDigit);
        return new string(arr);
    }

    /// <summary>
    ///     Splits the camel case.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <returns>IEnumerable&lt;System.String&gt;.</returns>
    public static IEnumerable<string> SplitCamelCase(this string source)
    {
        const string pattern = @"[A-Z][a-z]*|[a-z]+|\d+";
        var matches = Regex.Matches(source, pattern);
        foreach (Match match in matches)
        {
            yield return match.Value;
        }
    }
}