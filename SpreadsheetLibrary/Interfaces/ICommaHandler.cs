using System.Collections.Generic;

namespace SpreadsheetLibrary;

public interface ICommaHandler
{
    IEnumerable<string> CleanEscapedComma(IEnumerable<string> values);
}