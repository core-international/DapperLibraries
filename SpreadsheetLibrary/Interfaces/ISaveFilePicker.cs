#if NET40
using System.Threading.Tasks;
#endif

namespace SpreadsheetLibrary.Interfaces;

/// <summary>
///     ISaveFilePicker interface
/// </summary>
public interface ISaveFilePicker
{
    /// <summary>
    ///     Picks the file.
    /// </summary>
    /// <param name="fileName">Name of the file.</param>
    /// <returns>Task&lt;System.String&gt;.</returns>
    Task<string> PickFile(string fileName);
}