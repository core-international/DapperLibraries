using System.Threading.Tasks;

namespace SpreadsheetLibrary.Interfaces;

public interface ISaveFilePicker
{
    Task<(bool, string)> PickFile(string fileName);
}