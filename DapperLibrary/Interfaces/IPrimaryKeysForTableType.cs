using System.Data;

namespace DapperLibrary.Interfaces
{
    /// <summary>
    ///     Interface IPrimaryKeysForTableType
    /// </summary>
    public interface IPrimaryKeysForTableType
    {
        /// <summary>
        ///     Sets the type of the primary keys for table.
        /// </summary>
        /// <param name="table">The table.</param>
        /// <returns>System.String.</returns>
        public string SetPrimaryKeysForTableType(DataTable table);
    }
}