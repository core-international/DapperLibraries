using DapperLibrary;

#pragma warning disable IDE0130
namespace System.Data;
#pragma warning restore IDE0130

public static class DataTableEquivalence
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
                            string.Format(
                                DapperLibrary.Properties.Resources.AssertDataTable_IsEquivalent_The_type_of_of_columns_is_not_the_same_in_both_tables__Expected__0__Actual__1__for_index__2_,
                                expected.Columns[i].DataType, actual.Columns[i].DataType, i));
                    }
                }

                for (var i = 0; i < expected.Columns.Count; i++)
                {
                    if (expected.Columns[i].ColumnName != actual.Columns[i].ColumnName)
                    {
                        throw new DataTableCompareException(
                            string.Format(DapperLibrary.Properties.Resources.AssertDataTable_IsEquivalent_Column_names_do_not_match__Expected__0__Actual__1__for_index__2_,
                                expected.Columns[i].ColumnName, actual.Columns[i].ColumnName, i));
                    }
                }
            }
            else
            {
                throw new DataTableCompareException(DapperLibrary.Properties.Resources.AssertDataTable_IsEquivalent_Tables_do_not_have_the_same_number_of_columns);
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
                                string.Format(DapperLibrary.Properties.Resources.AssertDataTable_IsEquivalent_Cells_are_not_equal__In_Row__0__and_Column__1__Expected__2__Actual__3_,
                                    j, i, expected.Rows[j][i], actual.Rows[j][i]));
                        }
                    }
                }

                return;
            }

            throw new DataTableCompareException(string.Format(DapperLibrary.Properties.Resources.AssertDataTable_IsEquivalent_Rows_count_is_not_equal__Expected_0__Actual__1_,
                expected.Rows.Count, actual.Rows.Count));
        }

        if (expected == null)
        {
            throw new DataTableCompareException(DapperLibrary.Properties.Resources.AssertDataTable_IsEquivalent_Expected_table_is_null__But_Actual_table_is_not_);
        }

        if (actual == null)
        {
            throw new DataTableCompareException(DapperLibrary.Properties.Resources.AssertDataTable_IsEquivalent_Actual_table_is_null__But_expected_table_is_not_);
        }
    }
}
