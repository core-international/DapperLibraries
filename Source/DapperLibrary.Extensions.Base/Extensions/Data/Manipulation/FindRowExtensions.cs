#pragma warning disable IDE0130
namespace System.Data;
#pragma warning restore IDE0130

public static class FindRowExtensions
{
    /// <summary>
    /// Finds the first DataRow in <paramref name="table"/> that has identical field values
    /// (by column name) to the specified <paramref name="referenceRow"/>.
    /// </summary>
    public static DataRow? FindMatchingRow(this DataTable table, DataRow? referenceRow)
    {
        if (table == null)
            throw new ArgumentNullException(nameof(table));
        if (referenceRow == null)
            throw new ArgumentNullException(nameof(referenceRow));

        foreach (DataRow candidate in table.Rows)
        {
            if (RowsAreEqualByName(candidate, referenceRow))
                return candidate;
        }

        return null;
    }

    /// <summary>
    /// Helper to compare two DataRows by matching column names and values.
    /// </summary>
    public static bool RowsAreEqualByName(this DataRow row1, DataRow row2)
    {
        var table2 = row2.Table;
        foreach (DataColumn col in row1.Table.Columns)
        {
            // Only compare columns that exist in both tables
            if (!table2.Columns.Contains(col.ColumnName))
                continue;

            var val1 = row1[col];
            var val2 = row2[col.ColumnName];

            var bothNull = val1 == DBNull.Value && val2 == DBNull.Value;
            if (bothNull)
                continue;

            if (val1 == DBNull.Value || val2 == DBNull.Value)
                return false;

            if (!Equals(val1, val2))
                return false;
        }

        return true;
    }
}