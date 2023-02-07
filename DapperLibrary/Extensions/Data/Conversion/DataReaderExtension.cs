using System.Data;
using System.Data.Common;
using DapperLibrary.Internals.Extensions;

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
    public static DataTable ToDataTable(this DbDataReader? reader)
    {
        var table = new DataTable();
        if (reader != null)
        {
            table.Load(reader);
            reader.CloseDataReader();
        }

        return table;
    }

}