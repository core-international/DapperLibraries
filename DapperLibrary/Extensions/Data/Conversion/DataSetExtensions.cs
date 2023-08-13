using System.Data;

namespace DapperLibrary.Data.Conversion;

public static class DataSetExtensions
{
    public static string GetTableName(this DataTable table)
    {
        return string.IsNullOrEmpty(table.TableName) ? "Sheet" : table.TableName;
    }
}