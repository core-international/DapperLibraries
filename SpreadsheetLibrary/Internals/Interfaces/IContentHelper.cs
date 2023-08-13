using System.IO;

namespace SpreadsheetLibrary.Interfaces;

internal interface IContentHelper
{
    void CopyTo(MemoryStream memoryStream);

    long GetLength();

    bool IsXlsm();

    bool IsXlsx();
}