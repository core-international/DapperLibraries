using System.Collections.Generic;

namespace SpreadsheetLibrary.Interfaces;

public interface ICommaHandler
{
    /// <summary>
    ///     Cleans the escaped comma.
    /// </summary>
    /// <param name="values">The values.</param>
    /// <param name="culture">The culture.</param>
    /// <returns></returns>
    IEnumerable<string> CleanEscapedComma(IEnumerable<string> values);
}