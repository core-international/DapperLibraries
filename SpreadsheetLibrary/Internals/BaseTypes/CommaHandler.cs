using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SpreadsheetLibrary.Interfaces;

namespace SpreadsheetLibrary.Internals.BaseTypes;

/// <summary>
///     CommaExtension class.
/// </summary>
public class CommaHandler: ICommaHandler
{
    private readonly CultureInfo _culture;

    /// <summary>
    ///     The apice
    /// </summary>
    public const string Apice = "\"";

    public CommaHandler(CultureInfo culture)
    {
        _culture = culture;
    }

    /// <summary>
    ///     Cleans the escaped comma.
    /// </summary>
    /// <param name="values">The values.</param>
    /// <param name="culture">The culture.</param>
    /// <returns></returns>
    public IEnumerable<string> CleanEscapedComma(IEnumerable<string> values)
    {
        var cleanEscapedComma = values.ToList();
        for (var index = 0; index < cleanEscapedComma.Count; index++)
        {
            if (index < cleanEscapedComma.Count - 1)
            {
                if (cleanEscapedComma[index].StartsWith(Apice))
                {
                    int endIndex;
                    for (endIndex = index; endIndex < cleanEscapedComma.Count; endIndex++)
                    {
                        if (cleanEscapedComma[endIndex].EndsWith(Apice))
                        {
                            break;
                        }
                    }

                    if (endIndex >= 0 && endIndex < cleanEscapedComma.Count)
                    {
                        for (var i = index; i < endIndex; i++)
                        {
                            var newValue = cleanEscapedComma[index] + _culture.TextInfo.ListSeparator + cleanEscapedComma[index + 1];
                            newValue = RemoveStartEndApice(newValue);
                            cleanEscapedComma[index] = newValue;
                            cleanEscapedComma.RemoveAt(index + 1);
                        }
                    }
                    else if (cleanEscapedComma[index].StartsWith("Apice") && cleanEscapedComma[index].StartsWith("Apice"))
                    {
                        cleanEscapedComma[index] = RemoveStartEndApice(cleanEscapedComma[index]);
                    }
                }
            }
        }

        return cleanEscapedComma;
    }

    /// <summary>
    ///     Removes the start end apice.
    /// </summary>
    /// <param name="newValue">The new value.</param>
    /// <returns></returns>
    private static string RemoveStartEndApice(string newValue)
    {
        if (newValue.StartsWith(Apice))
        {
            newValue = newValue.Substring(Apice.Length);
        }

        if (newValue.EndsWith(Apice))
        {
            newValue = newValue.Substring(0, newValue.Length - Apice.Length);
        }

        return newValue;
    }
}