using System.Data;

namespace DapperLibrary.Extensions.Data.Conversion;

public static class DataSetExtensions
{
    public static string GetTableName(this DataTable table)
    {
        return string.IsNullOrEmpty(table.TableName) ? "Sheet" : table.TableName;
    }
}