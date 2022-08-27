using DapperLibrary.Interfaces;

namespace DapperLibrary.Model
{
    /// <summary>
    ///     ArchiveSetting class
    /// </summary>
    public class ArchiveSetting
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ArchiveSetting" /> class.
        /// </summary>
        /// <param name="prefixToArchive">The prefix to archive.</param>
        /// <param name="prefixArchived">The prefix archived.</param>
        /// <param name="isArchiveEnabled">if set to <c>true</c> [is archive enabled].</param>
        /// <param name="primaryKeysForTableType">Type of the primary keys for table.</param>
        public ArchiveSetting(string prefixToArchive, string prefixArchived, bool isArchiveEnabled,
            IPrimaryKeysForTableType primaryKeysForTableType)
        {
            PrefixToArchive = prefixToArchive;
            PrefixArchived = prefixArchived;
            IsArchiveEnabled = isArchiveEnabled;
            PrimaryKeysForTableType = primaryKeysForTableType;
        }

        /// <summary>
        ///     Gets or sets the prefix to archive.
        /// </summary>
        /// <value>The prefix to archive.</value>
        public string PrefixToArchive { get; set; }

        /// <summary>
        ///     Gets or sets the prefix archived.
        /// </summary>
        /// <value>The prefix archived.</value>
        public string PrefixArchived { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether this instance is archive enabled.
        /// </summary>
        /// <value><c>true</c> if this instance is archive enabled; otherwise, <c>false</c>.</value>
        public bool IsArchiveEnabled { get; set; }

        /// <summary>
        ///     Gets the type of the primary keys for table.
        /// </summary>
        /// <value>The type of the primary keys for table.</value>
        public IPrimaryKeysForTableType PrimaryKeysForTableType { get; }
    }
}