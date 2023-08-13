using System.Threading.Tasks;

namespace SpreadsheetLibrary;

public interface ISaveFilePicker
{
    Task<(bool, string)> PickFile(string fileName);
}