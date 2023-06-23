using System.IO;

namespace SpreadsheetLibrary.Internals.Interfaces;

internal interface IContentHelper
{
    void CopyTo(MemoryStream memoryStream);

    long GetLength();

    bool IsXlsm();

    bool IsXlsx();
}