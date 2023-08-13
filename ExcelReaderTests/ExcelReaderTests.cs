using System;
using System.Data;
using System.Globalization;
using System.IO;
using ExcelReaderTests.Utilities;
using SpreadsheetLibrary.Excel;

namespace ExcelReaderTests;

#if NET35 || NET40
[TestFixture]
#endif
public class ExcelReaderTests
{
#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_and_remove_empty_header_rows()
    {
        var dataTable = new FileInfo(@"TestData\EmptyRowsFromTop.xlsx").ToDataTable(new ExcelReaderOptions { HeaderRowIndex = 2 });

        var dt = new DataTable();

        dt.Columns.AddRange(new[]
        {
            new DataColumn("A"),
            new DataColumn("B"),
            new DataColumn("C")
        });

        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { "1", "2", "3" });

#if NET35 || NET40
        Assert.IsTrue(dataTable != null);
        Assert.IsTrue(3 == dataTable.Rows.Count);
#else
        Assert.NotNull(dataTable);
        Assert.Equal(3, dataTable.Rows.Count);
#endif
        DataTableAssert.DataTables(dataTable, dt);
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_and_remove_empty_rows()
    {
        var dataTable = new FileInfo(@"TestData\EmptyRows.xlsx").ToDataTable(new ExcelReaderOptions { RemoveEmptyRows = true });

        var dt = new DataTable();

        dt.Columns.AddRange(new[]
        {
            new DataColumn("A"),
            new DataColumn("B"),
            new DataColumn("C")
        });

        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { "1", "2", "3" });

#if NET35 || NET40
        Assert.IsTrue(dataTable != null);
        Assert.IsTrue(3 == dataTable.Rows.Count);
#else
        Assert.NotNull(dataTable);
        Assert.Equal(3, dataTable.Rows.Count);
#endif
        DataTableAssert.DataTables(dataTable, dt);
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_and_throws_an_exception_if_header_row_is_empty()
    {
        static void Act()
        {
            new FileInfo(@"TestData\EmptyRowsFromTop.xlsx").ToDataTable(new ExcelReaderOptions { HeaderRowIndex = 0 });
        }

#if NET35 || NET40
        try
        {
            Act();
            Assert.Fail();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e);
        }
#else
        Assert.Throws<ArgumentException>(Act);
#endif
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_bytes_with_known_edge_cases()
    {
        var path = new FileInfo(@"TestData\KnownEdgeCases.xlsx");
        var bytes = File.ReadAllBytes(path.FullName);
        var options = new ExcelReaderOptions { HeaderRowIndex = 1, SheetIndex = 1 };

        var dataTable = bytes.ToDataTable(options);

        var dt = new DataTable();

        var dateValue = DateTime.ParseExact("28/08/2021", "dd/MM/yyyy", CultureInfo.InvariantCulture)
            .ToString(CultureInfo.InvariantCulture);

        dt.Columns.AddRange(new[]
        {
            new DataColumn("Column1"),
            new DataColumn("B"),
            new DataColumn("B_" + Guid.NewGuid().ToString("N")),
            new DataColumn("C"),
            new DataColumn("Column2"),
            new DataColumn("D"),
            new DataColumn("TRUE"),
            new DataColumn("1"),
            new DataColumn(dateValue),
            new DataColumn("12.56")
        });

        dt.AddRow(new object[] { "1", "Value of B4", "3", string.Empty, "5", string.Empty, "7", string.Empty, string.Empty, "1325,48" });
        dt.AddRow(new object[] { string.Empty, string.Empty, "3", string.Empty, "4", string.Empty, string.Empty, "False", string.Empty, string.Empty });
        dt.AddRow(new object[] { "1", "7", "3", "4", dateValue, "6", "7", string.Empty, "1234.4895", string.Empty });

#if NET35 || NET40
        Assert.IsTrue(dataTable != null);
        Assert.IsTrue(3 == dataTable.Rows.Count);
#else
        Assert.NotNull(dataTable);
        Assert.Equal(3, dataTable.Rows.Count);
#endif
        DataTableAssert.ColumnsWithDuplication(dataTable, dt, 3);
        DataTableAssert.Rows(dataTable, dt);
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_via_sheet_name()
    {
        var dataTable = new FileInfo(@"TestData\CustomSheetNameAndPosition.xlsx").ToDataTable(new ExcelReaderOptions { SheetName = "Custom Sheet Name" });

        var dt = new DataTable();

        dt.Columns.AddRange(new[]
        {
            new DataColumn("A"),
            new DataColumn("B"),
            new DataColumn("C")
        });

        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { "1", "2", "3" });

#if NET35 || NET40
        Assert.IsTrue(dataTable != null);
        Assert.IsTrue(3 == dataTable.Rows.Count);
#else
        Assert.NotNull(dataTable);
        Assert.Equal(3, dataTable.Rows.Count);
#endif
        DataTableAssert.DataTables(dataTable, dt);
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_via_sheet_position()
    {
        var dataTable = new FileInfo(@"TestData\CustomSheetNameAndPosition.xlsx").ToDataTable(new ExcelReaderOptions { SheetIndex = 1 });

        var dt = new DataTable();

        dt.Columns.AddRange(new[]
        {
            new DataColumn("A"),
            new DataColumn("B"),
            new DataColumn("C")
        });

        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { "1", "2", "3" });

#if NET35 || NET40
        Assert.IsTrue(dataTable != null);
        Assert.IsTrue(3 == dataTable.Rows.Count);
#else
        Assert.NotNull(dataTable);
        Assert.Equal(3, dataTable.Rows.Count);
#endif
        DataTableAssert.DataTables(dataTable, dt);
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_via_sheet_position_and_sheet_name_throws_exception()
    {
        static void Act()
        {
            var tempQualifier = new ExcelReaderOptions { SheetName = "Custom Sheet Name", SheetIndex = 1 };
            new FileInfo(@"TestData\CustomSheetNameAndPosition.xlsx").ToDataTable(tempQualifier);
        }

#if NET35 || NET40
        try
        {
            Act();
            Assert.Fail();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e);
        }
#else
        Assert.Throws<ArgumentException>(Act);
#endif
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_with_duplicated_columns()
    {
        var dataTable = new FileInfo(@"TestData\DuplicatedColumns.xlsx").ToDataTable(new ExcelReaderOptions { AllowDuplicateColumns = true });

        var dt = new DataTable();

        dt.Columns.AddRange(new[]
        {
            new DataColumn("A"),
            new DataColumn("B"),
            new DataColumn("B_" + Guid.NewGuid().ToString("N")),
            new DataColumn("C")
        });

        dt.AddRow(new object[] { "1", "2", "3", "4" });
        dt.AddRow(new object[] { "1", "2", "3", "4" });
        dt.AddRow(new object[] { "1", "2", "3", "4" });

#if NET35 || NET40
        Assert.IsTrue(dataTable != null);
        Assert.IsTrue(3 == dataTable.Rows.Count);
#else
        Assert.NotNull(dataTable);
        Assert.Equal(3, dataTable.Rows.Count);
#endif
        DataTableAssert.ColumnsWithDuplication(dataTable, dt, 3);
        DataTableAssert.Rows(dataTable, dt);
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_with_empty_rows()
    {
        var dataTable = new FileInfo(@"TestData\EmptyRows.xlsx").ToDataTable(new ExcelReaderOptions { RemoveEmptyRows = false });

        var dt = new DataTable();

        dt.Columns.AddRange(new[]
        {
            new DataColumn("A"),
            new DataColumn("B"),
            new DataColumn("C")
        });

        dt.AddRow(new object[] { string.Empty, string.Empty, string.Empty });
        dt.AddRow(new object[] { string.Empty, string.Empty, string.Empty });
        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { string.Empty, string.Empty, string.Empty });
        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { string.Empty, string.Empty, string.Empty });
        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { string.Empty, string.Empty, string.Empty });
        dt.AddRow(new object[] { string.Empty, string.Empty, string.Empty });

#if NET35 || NET40
        Assert.IsTrue(dataTable != null);
        Assert.IsTrue(9 == dataTable.Rows.Count);
#else
        Assert.NotNull(dataTable);
        Assert.Equal(9, dataTable.Rows.Count);
#endif
        DataTableAssert.DataTables(dataTable, dt);
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_with_known_edge_cases()
    {
        var dataTable = new FileInfo(@"TestData\KnownEdgeCases.xlsx").ToDataTable(new ExcelReaderOptions { HeaderRowIndex = 1, SheetIndex = 1 });

        var dt = new DataTable();

        var dateValue =
            Convert.ToString(DateTime.ParseExact("28/08/2021", "dd/MM/yyyy", CultureInfo.InvariantCulture),
                CultureInfo.InvariantCulture);

        dt.Columns.AddRange(new[]
        {
            new DataColumn("Column1"),
            new DataColumn("B"),
            new DataColumn("B_" + Guid.NewGuid().ToString("N")),
            new DataColumn("C"),
            new DataColumn("Column2"),
            new DataColumn("D"),
            new DataColumn("TRUE"),
            new DataColumn("1"),
            new DataColumn(dateValue),
            new DataColumn("12.56")
        });

        dt.AddRow(new object[] { "1", "Value of B4", "3", string.Empty, "5", string.Empty, "7", string.Empty, string.Empty, "1325,48" });
        dt.AddRow(new object[] { string.Empty, string.Empty, "3", string.Empty, "4", string.Empty, string.Empty, "False", string.Empty, string.Empty });
        dt.AddRow(new object[] { "1", "7", "3", "4", dateValue, "6", "7", string.Empty, "1234.4895", string.Empty });

#if NET35 || NET40
        Assert.IsTrue(dataTable != null);
        Assert.IsTrue(3 == dataTable.Rows.Count);
#else
        Assert.NotNull(dataTable);
        Assert.Equal(3, dataTable.Rows.Count);
#endif
        DataTableAssert.ColumnsWithDuplication(dataTable, dt, 3);
        DataTableAssert.Rows(dataTable, dt);
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_with_max_column_option_that_is_larger_than_the_existing_columns()
    {
        var dataTable = new FileInfo(@"TestData\AdditionalColumns.xlsx").ToDataTable(new ExcelReaderOptions { MaxColumns = 20 });

        var dt = new DataTable();

        dt.Columns.AddRange(new[]
        {
            new DataColumn("A"),
            new DataColumn("B"),
            new DataColumn("C"),
            new DataColumn("D"),
            new DataColumn("E")
        });

        dt.AddRow(new object[] { "1", "2", "3", "4", "5" });
        dt.AddRow(new object[] { "1", "2", "3", "4", "5" });
        dt.AddRow(new object[] { "1", "2", "3", "4", "5" });

#if NET35 || NET40
        Assert.IsTrue(dataTable != null);
        Assert.IsTrue(3 == dataTable.Rows.Count);
#else
        Assert.NotNull(dataTable);
        Assert.Equal(3, dataTable.Rows.Count);
#endif
        DataTableAssert.DataTables(dataTable, dt);
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_with_max_columns_option()
    {
        var dataTable = new FileInfo(@"TestData\AdditionalColumns.xlsx").ToDataTable(new ExcelReaderOptions { MaxColumns = 3 });

        var dt = new DataTable();

        dt.Columns.AddRange(new[]
        {
            new DataColumn("A"),
            new DataColumn("B"),
            new DataColumn("C")
        });

        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { "1", "2", "3" });
        dt.AddRow(new object[] { "1", "2", "3" });

#if NET35 || NET40
        Assert.IsTrue(dataTable != null);
        Assert.IsTrue(3 == dataTable.Rows.Count);
#else
        Assert.NotNull(dataTable);
        Assert.Equal(3, dataTable.Rows.Count);
#endif
        DataTableAssert.DataTables(dataTable, dt);
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_excel_without_allowed_duplicated_columns_option_throws_exception()
    {
        static void Act()
        {
            new FileInfo(@"TestData\DuplicatedColumns.xlsx").ToDataTable(new ExcelReaderOptions { AllowDuplicateColumns = false });
        }

#if NET35 || NET40
        try
        {
            Act();
            Assert.Fail();
        }
        catch (DuplicateNameException e)
        {
            Console.WriteLine(e);
        }
#else
        Assert.Throws<DuplicateNameException>(Act);
#endif
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_xls_excel_with_known_edge_cases()
    {
        var dataTable = new FileInfo(@"TestData\KnownEdgeCases.xls").ToDataTable(new ExcelReaderOptions
        { HeaderRowIndex = 1, SheetIndex = 1, Format = ExcelReaderFormat.Xls });

        var dt = new DataTable();

        var dateValue =
            Convert.ToString(DateTime.ParseExact("28/08/2021", "dd/MM/yyyy", CultureInfo.InvariantCulture),
                CultureInfo.InvariantCulture);

        dt.Columns.AddRange(new[]
        {
            new DataColumn("Column1"),
            new DataColumn("B"),
            new DataColumn("B_" + Guid.NewGuid().ToString("N")),
            new DataColumn("C"),
            new DataColumn("Column2"),
            new DataColumn("D"),
            new DataColumn("TRUE"),
            new DataColumn("1"),
            new DataColumn(dateValue),
            new DataColumn("12.56")
        });

        dt.AddRow(new object[] { "1", "Value of B4", "3", string.Empty, "5", string.Empty, "7", string.Empty, string.Empty, "1325,48" });
        dt.AddRow(new object[] { string.Empty, string.Empty, "3", string.Empty, "4", string.Empty, string.Empty, "False", string.Empty, string.Empty });
        dt.AddRow(new object[] { "1", "7", "3", "4", dateValue, "6", "7", string.Empty, "1234.4895", string.Empty });

#if NET35 || NET40
        Assert.IsTrue(dataTable != null);
        Assert.IsTrue(3 == dataTable.Rows.Count);
#else
        Assert.NotNull(dataTable);
        Assert.Equal(3, dataTable.Rows.Count);
#endif
        DataTableAssert.ColumnsWithDuplication(dataTable, dt, 3);
        DataTableAssert.Rows(dataTable, dt);
    }

#if NET40
    [Test]
#elif !NET35
    [Fact]
#endif
    public void Load_xlsm_excel_with_known_edge_cases()
    {
        var dataTable = new FileInfo(@"TestData\KnownEdgeCases.xlsm").ToDataTable(new ExcelReaderOptions
        { HeaderRowIndex = 1, SheetIndex = 1, Format = ExcelReaderFormat.Xlsm });

        var dt = new DataTable();

        var dateValue =
            Convert.ToString(DateTime.ParseExact("28/08/2021", "dd/MM/yyyy", CultureInfo.InvariantCulture),
                CultureInfo.InvariantCulture);

        dt.Columns.AddRange(new[]
        {
            new DataColumn("Column1"),
            new DataColumn("B"),
            new DataColumn("B_" + Guid.NewGuid().ToString("N")),
            new DataColumn("C"),
            new DataColumn("Column2"),
            new DataColumn("D"),
            new DataColumn("TRUE"),
            new DataColumn("1"),
            new DataColumn(dateValue),
            new DataColumn("12.56")
        });

        dt.AddRow(new object[] { "1", "Value of B4", "3", string.Empty, "5", string.Empty, "7", string.Empty, string.Empty, "1325,48" });
        dt.AddRow(new object[] { string.Empty, string.Empty, "3", string.Empty, "4", string.Empty, string.Empty, "False", string.Empty, string.Empty });
        dt.AddRow(new object[] { "1", "7", "3", "4", dateValue, "6", "7", string.Empty, "1234.4895", string.Empty });

#if NET35 || NET40
        Assert.IsTrue(dataTable != null);
        Assert.IsTrue(3 == dataTable.Rows.Count);
#else
        Assert.NotNull(dataTable);
        Assert.Equal(3, dataTable.Rows.Count);
#endif
        DataTableAssert.ColumnsWithDuplication(dataTable, dt, 3);
        DataTableAssert.Rows(dataTable, dt);
    }
}