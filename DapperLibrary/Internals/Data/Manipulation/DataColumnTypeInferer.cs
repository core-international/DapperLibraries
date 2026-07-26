using System;
using System.Data;
using System.Globalization;

namespace DapperLibrary.Data.Manipulation;

internal static class DataColumnTypeInferer
{
    public static DataTable SetColumnType(
        DataTable table,
        string columnName,
        CultureInfo? culture = null)
    {
        var columnTypeInfo = InferColumnType(table, columnName, culture);
        var transformedTable = DataTableSchemaTransformer.CloneWithModifiedColumn(
            table,
            columnName,
            columnTypeInfo,
            culture);
        return transformedTable;
    }

    public static ColumnTypeInfo InferColumnType(
        DataTable table,
        string columnName,
        CultureInfo? culture = null)
    {
        ColumnTypeInfo returnValue;
        if (table == null)
        {
            throw new ArgumentNullException(nameof(table));
        }

        if (!table.Columns.Contains(columnName))
        {
            throw new ArgumentException($@"Column '{columnName}' does not exist in table '{table.TableName}'.",
                nameof(columnName));
        }

        culture ??= CultureInfo.InvariantCulture;

        var canBeBool = true;
        var canBeInt = true;
        var canBeLong = true;
        var canBeDecimal = true;
        var canBeDateTime = true;

        var maxStringLength = 0;

        foreach (DataRow row in table.Rows)
        {
            if (row.IsNull(columnName))
            {
                continue;
            }

            var value = row[columnName].ToString().Trim();

            if (value.Length == 0)
            {
                continue;
            }

            maxStringLength = Math.Max(maxStringLength, value.Length);

            if (canBeBool && !bool.TryParse(value, out _))
            {
                canBeBool = false;
            }

            if (canBeInt && !int.TryParse(value, NumberStyles.Integer, culture, out _))
            {
                canBeInt = false;
            }

            if (canBeLong && !long.TryParse(value, NumberStyles.Integer, culture, out _))
            {
                canBeLong = false;
            }

            if (canBeDecimal && !decimal.TryParse(value, NumberStyles.Number, culture, out _))
            {
                canBeDecimal = false;
            }

            if (canBeDateTime && !DateTime.TryParse(value, culture, DateTimeStyles.None, out _))
            {
                canBeDateTime = false;
            }
        }

        if (canBeBool)
        {
            returnValue = new ColumnTypeInfo { DataType = typeof(bool) };
        }
        else if (canBeInt)
        {
            returnValue = new ColumnTypeInfo { DataType = typeof(int) };
        }
        else if (canBeLong)
        {
            returnValue = new ColumnTypeInfo { DataType = typeof(long) };
        }
        else if (canBeDecimal)
        {
            returnValue = new ColumnTypeInfo { DataType = typeof(decimal) };
        }
        else if (canBeDateTime)
        {
            returnValue = new ColumnTypeInfo { DataType = typeof(DateTime) };
        }
        else returnValue = new ColumnTypeInfo
        {
            // String fallback
            DataType = typeof(string),
            StringLength = RoundUpToNearest50(maxStringLength)
        };
        
        return returnValue;
    }

    private static int RoundUpToNearest50(int value)
    {
        if (value <= 0)
        {
            return 50;
        }

        return (value + 49) / 50 * 50;
    }
}