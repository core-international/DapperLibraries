using System.Collections.Generic;

namespace SpreadsheetLibrary.Interfaces;

public interface ICommaHandler
{
    IEnumerable<string> CleanEscapedComma(IEnumerable<string> values);
}