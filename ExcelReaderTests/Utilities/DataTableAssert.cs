using System;
using System.Data;
using System.Globalization;

namespace ExcelReaderTests.Utilities;

public static class DataTableAssert
{
    public static void Columns(DataTable actual, DataTable expected)
    {
        for (var headerIndex = 0; headerIndex < expected.Columns.Count; headerIndex++)
        {
            var expectedValue = expected.Columns[headerIndex].ToString();
            var excelValue = actual.Columns[headerIndex].ToString();

#if NET35 || NET40
            Assert.IsTrue(expectedValue.ToLower()== excelValue.ToLower());
#else
            Assert.Equal(expectedValue, excelValue, true);
#endif
        }
    }

    public static void ColumnsWithDuplication(DataTable actual, DataTable expected, int duplicatedColumnNumber)
    {
        for (var headerIndex = 0; headerIndex < expected.Columns.Count; headerIndex++)
        {
            var expectedValue = Convert.ToString(expected.Columns[headerIndex], CultureInfo.InvariantCulture);
            var excelValue = Convert.ToString(actual.Columns[headerIndex], CultureInfo.InvariantCulture);

            if (headerIndex == duplicatedColumnNumber - 1)
            {
#if NET35 || NET40
                Assert.IsTrue(expectedValue!=null);
                Assert.IsTrue(!string.IsNullOrEmpty(expectedValue));
                Assert.IsTrue(excelValue != null && excelValue.Length == expectedValue.Length);
#else
                Assert.NotNull(expectedValue);
                Assert.NotEmpty(expectedValue);
                Assert.True(excelValue != null && excelValue.Length == expectedValue.Length);
#endif
                continue;
            }

#if NET35 || NET40
            Assert.IsTrue(expectedValue?.ToLower()== excelValue?.ToLower());
#else
            Assert.Equal(expectedValue, excelValue, true);
#endif
        }
    }

    public static void DataTables(DataTable actual, DataTable expected)
    {
        Columns(actual, expected);
        Rows(actual, expected);
    }

    public static void Rows(DataTable actual, DataTable expected)
    {
        for (var rowIndex = 0; rowIndex < expected.Rows.Count; rowIndex++)
        for (var colIndex = 0; colIndex < expected.Rows[rowIndex].ItemArray.Length; colIndex++)
        {
            var expectedValue = expected.Rows[rowIndex].ItemArray[colIndex]?.ToString();
            var excelValue = actual.Rows[rowIndex][colIndex].ToString();
#if NET35 || NET40
            Assert.IsTrue(expectedValue== excelValue);
#else
            Assert.Equal(expectedValue, excelValue);
#endif
            }
    }
}