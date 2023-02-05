using System;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.BaseTypes;
using DapperLibrary.Model;

namespace DapperLibrary.Extensions.Data.Manipulation;

public static class EncloseExtension
{
    /// <summary>
    /// Encloses the in identifiers.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="name">The name.</param>
    /// <returns></returns>
    public static string EncloseInIdentifiers(this DapperContext context, string? name)
    {
        return context.DatabaseModel.EncloseInIdentifiers(name);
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
    /// Makes the safe.
    /// </summary>
    /// <param name="databaseModel"></param>
    /// <param name="inputValue">The input value.</param>
    /// <param name="maxColumnLength">The maximum column length.</param>
    /// <param name="firstLetterUppercase"></param>
    /// <returns></returns>
    public static string MakeSafe(this DatabaseModel databaseModel, string? inputValue, int maxColumnLength,
        bool firstLetterUppercase)
    {
        var name = inputValue?.Trim();

        name = (firstLetterUppercase ? name?.EnsureFirstLetterUpper() : name) ?? string.Empty;
        return databaseModel.EncloseInIdentifiers(name.Substring(0, Math.Min(maxColumnLength, name.Length)));
    }
}