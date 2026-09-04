using System;
using System.Data;
using System.Globalization;

namespace DapperLibrary.Data.Manipulation;

internal static class DataTableSchemaTransformer
{
    public static DataTable CloneWithModifiedColumn(
        DataTable source,
        string columnName,
        ColumnTypeInfo newColumnInfo,
        CultureInfo? culture = null)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (!source.Columns.Contains(columnName))
            throw new ArgumentException($@"Column '{columnName}' does not exist in table '{source.TableName}'.",
                nameof(columnName));

        if (culture == null)
        {
            culture = CultureInfo.InvariantCulture;
        }

        // 1. Clone schema (NO rows)
        var target = source.Clone();
        target.TableName = source.TableName;

        // 2. Modify column definition safely
        DataColumn column = target.Columns[columnName];
        column.DataType = newColumnInfo.DataType;

        if (newColumnInfo.DataType == typeof(string))
        {
            column.MaxLength = newColumnInfo.StringLength ?? -1;
        }

        // 3. Copy & convert data
        foreach (DataRow sourceRow in source.Rows)
        {
            var targetRow = target.NewRow();

            foreach (DataColumn col in source.Columns)
            {
                if (col.ColumnName == columnName)
                {
                    targetRow[col.ColumnName] =
                        ConvertValue(
                            sourceRow[col],
                            newColumnInfo.DataType,
                            culture);
                }
                else
                {
                    targetRow[col.ColumnName] = sourceRow[col];
                }
            }

            target.Rows.Add(targetRow);
        }

        return target;
    }

    private static object ConvertValue(
        object value,
        Type targetType,
        CultureInfo culture)
    {
        if (value == DBNull.Value)
            return DBNull.Value;

        var str = value.ToString();
        if (str != null) str = str.Trim();
        if (string.IsNullOrEmpty(str))
            return DBNull.Value;

        return Convert.ChangeType(str, targetType, culture);
    }
}