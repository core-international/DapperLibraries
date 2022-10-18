using DapperLibrary.Extensions.Data.Access;
using System.Data;
using System.Data.Common;

namespace DapperLibrary.Extensions.Data.Conversion;

/// <summary>
///     DataReaderExtension class
/// </summary>
public static class DataReaderExtension
{
    /// <summary>
    ///     Converts to data table.
    /// </summary>
    /// <param name="reader">The reader.</param>
    /// <returns>DataTable.</returns>
    public static DataTable ToDataTable(this DbDataReader reader)
    {
        var table = new DataTable();
        table.Load(reader);
        reader.CloseDataReader();
        return table;
    }
}