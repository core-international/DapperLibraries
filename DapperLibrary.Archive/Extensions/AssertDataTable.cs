using System.Data;
using DapperLibrary.Exceptions;

namespace DapperLibrary.Extensions.Data.Manipulation;

public static class AssertDataTable
{
    public static void IsEquivalent(this DataTable? expected, DataTable? actual)
    {
        if (expected == null && actual == null)
        {
            return;
        }

        if (expected != null && actual != null)
        {
            if (expected.Columns.Count == actual.Columns.Count)
            {
                for (var i = 0; i < expected.Columns.Count; i++)
                {
                    if (expected.Columns[i].DataType != actual.Columns[i].DataType)
                    {
                        throw new DataTableCompareException(
                            $"The type of of columns is not the same in both tables! Expected:{expected.Columns[i].DataType} Actual:{actual.Columns[i].DataType} for index {i}");
                    }
                }

                for (var i = 0; i < expected.Columns.Count; i++)
                {
                    if (expected.Columns[i].ColumnName != actual.Columns[i].ColumnName)
                    {
                        throw new DataTableCompareException(
                            $"Column names do not match! Expected:{expected.Columns[i].ColumnName} Actual:{actual.Columns[i].ColumnName} for index {i}");
                    }
                }
            }
            else
            {
                throw new DataTableCompareException("Tables do not have the same number of columns");
            }

            if (expected.Rows.Count == actual.Rows.Count)
            {
                for (var i = 0; i < expected.Columns.Count; i++)
                {
                    for (var j = 0; j < expected.Rows.Count; j++)
                    {
                        if (!expected.Rows[j][i].Equals(actual.Rows[j][i]))
                        {
                            throw new DataTableCompareException(
                                $"Cells are not equal! In Row {j} and Column {i} Expected {expected.Rows[j][i]} Actual {actual.Rows[j][i]}");
                        }
                    }
                }

                return;
            }

            throw new DataTableCompareException($"Rows count is not equal! Expected{expected.Rows.Count} Actual {actual.Rows.Count}");
        }

        if (expected == null)
        {
            throw new DataTableCompareException("Expected table is null! But Actual table is not.");
        }

        if (actual == null)
        {
            throw new DataTableCompareException("Actual table is null! But expected table is not.");
        }
    }
}
