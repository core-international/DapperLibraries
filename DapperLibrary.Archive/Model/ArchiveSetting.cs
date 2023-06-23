using DapperLibrary.Interfaces;

namespace DapperLibrary.Archive.Model;

public class ArchiveSetting
{
    public ArchiveSetting(string prefixToArchive, string prefixArchived, bool isArchiveEnabled,
        IPrimaryKeysForTableType primaryKeysForTableType)
    {
        PrefixToArchive = prefixToArchive;
        PrefixArchived = prefixArchived;
        IsArchiveEnabled = isArchiveEnabled;
        PrimaryKeysForTableType = primaryKeysForTableType;
    }

    public string PrefixToArchive { get; set; }

    public string PrefixArchived { get; set; }

    public bool IsArchiveEnabled { get; set; }

    public IPrimaryKeysForTableType PrimaryKeysForTableType { get; }
}