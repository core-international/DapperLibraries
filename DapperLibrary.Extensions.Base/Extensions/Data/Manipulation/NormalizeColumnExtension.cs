using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;

namespace DapperLibrary;

public static class NormalizeColumnExtension
{
    public static DataTable NormalizeAllColumns(this DataTable table, CultureInfo? culture = null)
    {
        if (culture == null)
            culture = CultureInfo.InvariantCulture;

        foreach (DataColumn column in table.Columns)
            table.NormalizeColumnValues(column.ColumnName, culture);
        return table;
    }

    public static void NormalizeColumnValues(this DataTable table, string columnName, CultureInfo? culture = null)
    {
        if (table == null)
            return;
        if (!table.Columns.Contains(columnName))
            return;

        if (culture == null)
            culture = CultureInfo.InvariantCulture;

        DataColumn column = table.Columns[columnName];
        Type targetType = column.DataType;

        foreach (DataRow row in table.Rows)
        {
            if (row.IsNull(column))
                continue;

            object value = row[column];

            try
            {
                // Already correct type
                if (value.GetType() == targetType)
                    continue;

                object convertedValue;

                // Handle strings explicitly
                if (targetType == typeof(string))
                    convertedValue = value.ToString();
                else if (targetType.IsEnum)
                    convertedValue = Enum.Parse(targetType, value.ToString(), true);
                else if (targetType == typeof(Guid))
                {
                    if (value.ToString().TryParseGuid(out var guid))
                    {
                        convertedValue = guid;
                    }
                    else
                    {
                        convertedValue = Guid.Empty;
                    }
                }
                else if (targetType == typeof(DateTime))
                    convertedValue = DateTime.Parse(value.ToString(), culture);
                else if (targetType == typeof(bool))
                    convertedValue = Convert.ToBoolean(value, culture);
                else if (value is IConvertible)
                    convertedValue = Convert.ChangeType(value, targetType, culture);
                else if (targetType == typeof(DateTime))
                    convertedValue = DateTime.Parse(value.ToString(), culture);
                else if (targetType == typeof(bool))
                    convertedValue = Convert.ToBoolean(value, culture);
                else if (value is IConvertible)
                    convertedValue = Convert.ChangeType(value, targetType, culture);
                else
                    continue;

                row[column] = convertedValue;
            }
            catch (Exception ex)
            {
                // Ignore invalid conversions (optional: log here)
                LoggerFactoryContainer.Instance.LoggerFactory.GetLogger().Debug(ex);
            }
        }
    }
}