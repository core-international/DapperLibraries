using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DapperLibrary.DbContexts;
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
    /// Encloses the in identifiers.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="name">The name.</param>
    /// <returns></returns>
    public static string EncloseInIdentifiers(this DapperContext context,string? name)
    {
        return EncloseInIdentifiers(context.DatabaseModel, name);
    }

    /// <summary>
    /// Encloses the in identifiers.
    /// </summary>
    /// <param name="contextDatabaseModel">The context database model.</param>
    /// <param name="name">The name.</param>
    /// <returns></returns>
    public static string EncloseInIdentifiers(this DatabaseModel contextDatabaseModel, string? name)
    {
        if (name != null && !name.StartsWith(contextDatabaseModel.BeginDelimiter))
        {
            name = $"{contextDatabaseModel.BeginDelimiter}{name}";
        }

        if (name != null && !name.EndsWith(contextDatabaseModel.EndDelimiter))
        {
            name = $"{name}{contextDatabaseModel.EndDelimiter}";
        }

        return name ?? string.Empty;
    }

    /// <summary>
    /// Removes the identifiers.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="value">The value.</param>
    /// <returns></returns>
    public static string RemoveIdentifiers(this DapperContext context, string? value)
    {
        return RemoveIdentifiers(context.DatabaseModel, value);
    }

    /// <summary>
    /// Removes the identifiers.
    /// </summary>
    /// <param name="contextDatabaseModel">The context database model.</param>
    /// <param name="value">The value.</param>
    /// <returns></returns>
    public static string RemoveIdentifiers(this DatabaseModel contextDatabaseModel, string? value)
    {
        return value.TrimStart(contextDatabaseModel.BeginDelimiter).TrimEnd(contextDatabaseModel.EndDelimiter);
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
    /// Makes the safe.
    /// </summary>
    /// <param name="inputValue">The input value.</param>
    /// <param name="maxColumnLength">The maximum column length.</param>
    /// <param name="firstLetterUppercase"></param>
    /// <returns></returns>
    public static string MakeSafe(this string? inputValue, DatabaseModel databaseModel, int maxColumnLength, bool firstLetterUppercase)
    {
        var name = inputValue?.Trim();

        name = ((firstLetterUppercase) ? name?.EnsureFirstLetterUpper() : name) ?? string.Empty;
        return databaseModel.EncloseInIdentifiers(name.Substring(0, Math.Min(maxColumnLength, name.Length)));
    }
}