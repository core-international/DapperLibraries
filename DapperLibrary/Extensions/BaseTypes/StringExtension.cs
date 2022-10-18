using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DapperLibrary.Model;
using Newtonsoft.Json.Linq;

namespace DapperLibrary.Extensions.BaseTypes;

/// <summary>
///     StringExtension class.
/// </summary>
public static class StringExtension
{
    /// <summary>
    ///     Cleans the column name removing spaces.
    /// </summary>
    /// <param name="value">Name of the argument column.</param>
    /// <returns>System.String.</returns>
    public static string CleanColumnNameRemovingSpaces(this string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value!.Replace(" ", "");
    }

    /// <summary>
    ///     Encloses the in identifiers.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns>System.String.</returns>
    public static string EncloseInIdentifiers(this string? name)
    {
        if (name != null && !name.StartsWith(DatabaseModel.Instance.BeginDelimiter))
        {
            name = $"{DatabaseModel.Instance.BeginDelimiter}{name}";
        }

        if (name != null && !name.EndsWith(DatabaseModel.Instance.EndDelimiter))
        {
            name = $"{name}{DatabaseModel.Instance.EndDelimiter}";
        }

        return name ?? string.Empty;
    }

    /// <summary>
    ///     Ensures the first letter upper.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns></returns>
    public static string EnsureFirstLetterUpper(this string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        value = value!.Substring(0, 1).ToUpper() + (value.Length > 1 ? value.Substring(1) : string.Empty);
        return value;
    }

    /// <summary>
    ///     Removes the identifiers.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns></returns>
    public static string RemoveIdentifiers(this string? value)
    {
        return value.TrimStart(DatabaseModel.Instance.BeginDelimiter).TrimEnd(DatabaseModel.Instance.EndDelimiter);
    }

    /// <summary>
    ///     Replaces the non alphabetic.
    /// </summary>
    /// <param name="value">The string.</param>
    /// <returns>System.String.</returns>
    public static string ReplaceNonAlphabetic(this string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var arr = value!.ToCharArray();

        arr = Array.FindAll(arr, char.IsLetter);
        return new string(arr);
    }

    /// <summary>
    ///     Replaces the non alpha numeric.
    /// </summary>
    /// <param name="value">The string.</param>
    /// <returns>System.String.</returns>
    public static string ReplaceNonAlphaNumeric(this string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var arr = value!.ToCharArray();

        arr = Array.FindAll(arr, char.IsLetterOrDigit);
        return new string(arr);
    }

    /// <summary>
    ///     Splits the camel case.
    /// </summary>
    /// <param name="value">The source.</param>
    /// <returns>IEnumerable&lt;System.String&gt;.</returns>
    public static IEnumerable<string> SplitCamelCase(this string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            yield return string.Empty;
        }

        const string pattern = @"[A-Z][a-z]*|[a-z]+|\d+";
        var matches = Regex.Matches(value!, pattern);
        foreach (Match match in matches)
        {
            yield return match.Value;
        }
    }

    /// <summary>
    ///     Trims the end.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="stringsToTrim">The strings to trim.</param>
    /// <returns></returns>
    public static string TrimEnd(this string? value, params string[] stringsToTrim)
    {
        if (string.IsNullOrEmpty(value) || stringsToTrim.All(string.IsNullOrEmpty))
        {
            return value ?? string.Empty;
        }

        string stringToTrim = "";
        while (stringsToTrim.Any(s =>
               {
                   var endsWith = value!.EndsWith(s);
                   if (endsWith)
                   {
                       stringToTrim = s;
                   }

                   return endsWith;
               }))
        {
            value = (value ?? string.Empty).Substring(0, value?.Length ?? 0 - stringToTrim.Length);
        }

        return value ?? string.Empty;
    }

    /// <summary>
    ///     Trims the start.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="stringsToTrim">The strings to trim.</param>
    /// <returns></returns>
    public static string TrimStart(this string? value, params string[] stringsToTrim)
    {
        if (string.IsNullOrEmpty(value) || stringsToTrim.All(string.IsNullOrEmpty))
        {
            return value ?? string.Empty;
        }

        string stringToTrim = "";
        while (stringsToTrim.Any(s =>
               {
                   var endsWith = value!.EndsWith(s);
                   if (endsWith)
                   {
                       stringToTrim = s;
                   }

                   return endsWith;
               }))
        {
            value = (value ?? string.Empty).Substring(stringToTrim.Length);
        }

        return (value ?? string.Empty);
    }

    /// <summary>
    /// Trims the specified strings to trim.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="stringsToTrim">The strings to trim.</param>
    /// <returns></returns>
    public static string Trim(this string? value, params string[] stringsToTrim)
    {
        return value.TrimStart(stringsToTrim).TrimEnd(stringsToTrim);
    }

    /// <summary>
    /// Makes the safe.
    /// </summary>
    /// <param name="inputValue">The input value.</param>
    /// <param name="maxColumnLength">The maximum column length.</param>
    /// <param name="firstLetterUppercase"></param>
    /// <returns></returns>
    public static string MakeSafe(this string? inputValue, int maxColumnLength, bool firstLetterUppercase)
    {
        var name = inputValue?.Trim();

        name = ((firstLetterUppercase)?name?.EnsureFirstLetterUpper():name) ?? string.Empty;
        return name.Substring(0, Math.Min(maxColumnLength, name.Length)).EncloseInIdentifiers();
    }
}