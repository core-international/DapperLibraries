using System;
using System.Data;
using System.Globalization;
using System.IO;
using ExcelReaderTests.Utilities;
using SpreadsheetLibrary.Excel;
using SpreadsheetLibrary.Model.Excel;
using Xunit;

namespace ExcelReaderTests
{
    public class ExcelReaderTests
    {
        [Fact]
        public void Load_excel_and_remove_empty_header_rows()
        {
            // Act
            ExcelReaderOptions tempQualifier = new ExcelReaderOptions { HeaderRowIndex = 2 };
            var dataTable = (DataTable)ExcelReader.GetExcelReader().ToDataTable(@"TestData\EmptyRowsFromTop.xlsx", tempQualifier);

            // Assert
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

            Assert.NotNull(dataTable);
            Assert.Equal(3, dataTable.Rows.Count);
            DataTableAssert.DataTables(dataTable, dt);
        }

        [Fact]
        public void Load_excel_and_remove_empty_rows()
        {
            // Act
            ExcelReaderOptions tempQualifier = new ExcelReaderOptions { RemoveEmptyRows = true };
            var dataTable = (DataTable)ExcelReader.GetExcelReader().ToDataTable(@"TestData\EmptyRows.xlsx", tempQualifier);

            // Assert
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

            Assert.NotNull(dataTable);
            Assert.Equal(3, dataTable.Rows.Count);
            DataTableAssert.DataTables(dataTable, dt);
        }

        [Fact]
        public void Load_excel_and_throws_an_exception_if_header_row_is_empty()
        {
            // Act
            static void Act()
            {
                ExcelReaderOptions tempQualifier = new ExcelReaderOptions { HeaderRowIndex = 0 };
                ExcelReader.GetExcelReader().ToDataTable(@"TestData\EmptyRowsFromTop.xlsx", tempQualifier);
            }

            // Assert
            Assert.Throws<ArgumentException>(Act);
        }

        [Fact]
        public void Load_excel_bytes_with_known_edge_cases()
        {
            // Arrange
            var path = @"TestData\KnownEdgeCases.xlsx";
            var bytes = File.ReadAllBytes(path);
            // Excel has first sheet hidden.
            var options = new ExcelReaderOptions { HeaderRowIndex = 1, SheetIndex = 1 };

            // Act
            var dataTable = (DataTable)ExcelReader.GetExcelReader().ToDataTable(bytes, options);

            // Assert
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

            dt.AddRow(new object[] { "1", "Value of B4", "3", "", "5", "", "7", "", "", "1325,48" });
            dt.AddRow(new object[] { "", "", "3", "", "4", "", "", "False", "", "" });
            dt.AddRow(new object[] { "1", "7", "3", "4", dateValue, "6", "7", "", "1234.4895", "" });

            Assert.NotNull(dataTable);
            Assert.Equal(3, dataTable.Rows.Count);
            DataTableAssert.ColumnsWithDuplication(dataTable, dt, 3);
            DataTableAssert.Rows(dataTable, dt);
        }

        [Fact]
        public void Load_excel_via_sheet_name()
        {
            // Act
            ExcelReaderOptions tempQualifier = new ExcelReaderOptions { SheetName = "Custom Sheet Name" };
            var dataTable = (DataTable)ExcelReader.GetExcelReader().ToDataTable(@"TestData\CustomSheetNameAndPosition.xlsx", tempQualifier);

            // Assert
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

            Assert.NotNull(dataTable);
            Assert.Equal(3, dataTable.Rows.Count);
            DataTableAssert.DataTables(dataTable, dt);
        }

        [Fact]
        public void Load_excel_via_sheet_position()
        {
            // Act
            ExcelReaderOptions tempQualifier = new ExcelReaderOptions { SheetIndex = 1 };
            var dataTable = (DataTable)ExcelReader.GetExcelReader().ToDataTable(@"TestData\CustomSheetNameAndPosition.xlsx", tempQualifier);

            // Assert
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

            Assert.NotNull(dataTable);
            Assert.Equal(3, dataTable.Rows.Count);
            DataTableAssert.DataTables(dataTable, dt);
        }

        [Fact]
        public void Load_excel_via_sheet_position_and_sheet_name_throws_exception()
        {
            // Act
            static void Act()
            {
                ExcelReaderOptions tempQualifier = new ExcelReaderOptions { SheetName = "Custom Sheet Name", SheetIndex = 1 };
                ExcelReader.GetExcelReader().ToDataTable(@"TestData\CustomSheetNameAndPosition.xlsx", tempQualifier);
            }

            // Assert
            Assert.Throws<ArgumentException>(Act);
        }

        [Fact]
        public void Load_excel_with_duplicated_columns()
        {
            // Act
            ExcelReaderOptions tempQualifier = new ExcelReaderOptions { AllowDuplicateColumns = true };
            var dataTable = (DataTable)ExcelReader.GetExcelReader().ToDataTable(@"TestData\DuplicatedColumns.xlsx", tempQualifier);

            // Assert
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

            Assert.NotNull(dataTable);
            Assert.Equal(3, dataTable.Rows.Count);
            DataTableAssert.ColumnsWithDuplication(dataTable, dt, 3);
            DataTableAssert.Rows(dataTable, dt);
        }

        [Fact]
        public void Load_excel_with_empty_rows()
        {
            // Act
            // Each empty row contains formatting so that excel also knows that it is the row to include.
            ExcelReaderOptions tempQualifier = new ExcelReaderOptions { RemoveEmptyRows = false };
            var dataTable = (DataTable)ExcelReader.GetExcelReader().ToDataTable(@"TestData\EmptyRows.xlsx", tempQualifier);

            // Assert
            var dt = new DataTable();

            dt.Columns.AddRange(new[]
            {
                new DataColumn("A"),
                new DataColumn("B"),
                new DataColumn("C")
            });

            dt.AddRow(new object[] { "", "", "" });
            dt.AddRow(new object[] { "", "", "" });
            dt.AddRow(new object[] { "1", "2", "3" });
            dt.AddRow(new object[] { "", "", "" });
            dt.AddRow(new object[] { "1", "2", "3" });
            dt.AddRow(new object[] { "", "", "" });
            dt.AddRow(new object[] { "1", "2", "3" });
            dt.AddRow(new object[] { "", "", "" });
            dt.AddRow(new object[] { "", "", "" });

            Assert.NotNull(dataTable);
            Assert.Equal(9, dataTable.Rows.Count);
            DataTableAssert.DataTables(dataTable, dt);
        }

        [Fact]
        public void Load_excel_with_known_edge_cases()
        {
            // Act
            // Excel has first sheet hidden.
            ExcelReaderOptions tempQualifier = new ExcelReaderOptions { HeaderRowIndex = 1, SheetIndex = 1 };
            var dataTable = (DataTable)ExcelReader.GetExcelReader().ToDataTable(@"TestData\KnownEdgeCases.xlsx", tempQualifier);

            // Assert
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

            dt.AddRow(new object[] { "1", "Value of B4", "3", "", "5", "", "7", "", "", "1325,48" });
            dt.AddRow(new object[] { "", "", "3", "", "4", "", "", "False", "", "" });
            dt.AddRow(new object[] { "1", "7", "3", "4", dateValue, "6", "7", "", "1234.4895", "" });

            Assert.NotNull(dataTable);
            Assert.Equal(3, dataTable.Rows.Count);
            DataTableAssert.ColumnsWithDuplication(dataTable, dt, 3);
            DataTableAssert.Rows(dataTable, dt);
        }

        [Fact]
        public void Load_excel_with_max_column_option_that_is_larger_than_the_existing_columns()
        {
            // Act
            ExcelReaderOptions tempQualifier = new ExcelReaderOptions { MaxColumns = 20 };
            var dataTable = (DataTable)ExcelReader.GetExcelReader().ToDataTable(@"TestData\AdditionalColumns.xlsx", tempQualifier);

            // Assert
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

            Assert.NotNull(dataTable);
            Assert.Equal(3, dataTable.Rows.Count);
            DataTableAssert.DataTables(dataTable, dt);
        }

        [Fact]
        public void Load_excel_with_max_columns_option()
        {
            // Act
            ExcelReaderOptions tempQualifier = new ExcelReaderOptions { MaxColumns = 3 };
            var dataTable = (DataTable)ExcelReader.GetExcelReader().ToDataTable(@"TestData\AdditionalColumns.xlsx", tempQualifier);

            // Assert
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

            Assert.NotNull(dataTable);
            Assert.Equal(3, dataTable.Rows.Count);
            DataTableAssert.DataTables(dataTable, dt);
        }

        [Fact]
        public void Load_excel_without_allowed_duplicated_columns_option_throws_exception()
        {
            // Act
            static void Act()
            {
                ExcelReaderOptions tempQualifier = new ExcelReaderOptions { AllowDuplicateColumns = false };
                ExcelReader.GetExcelReader().ToDataTable(@"TestData\DuplicatedColumns.xlsx", tempQualifier);
            }

            // Assert
            Assert.Throws<DuplicateNameException>(Act);
        }

        [Fact]
        public void Load_xls_excel_with_known_edge_cases()
        {
            // Act
            // Excel has first sheet hidden.
            ExcelReaderOptions tempQualifier = new ExcelReaderOptions { HeaderRowIndex = 1, SheetIndex = 1, Format = ExcelReaderFormat.Xls };
            var dataTable = (DataTable)ExcelReader.GetExcelReader().ToDataTable(@"TestData\KnownEdgeCases.xls", tempQualifier);

            // Assert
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

            dt.AddRow(new object[] { "1", "Value of B4", "3", "", "5", "", "7", "", "", "1325,48" });
            dt.AddRow(new object[] { "", "", "3", "", "4", "", "", "False", "", "" });
            dt.AddRow(new object[] { "1", "7", "3", "4", dateValue, "6", "7", "", "1234.4895", "" });

            Assert.NotNull(dataTable);
            Assert.Equal(3, dataTable.Rows.Count);
            DataTableAssert.ColumnsWithDuplication(dataTable, dt, 3);
            DataTableAssert.Rows(dataTable, dt);
        }

        [Fact]
        public void Load_xlsm_excel_with_known_edge_cases()
        {
            // Act
            // Excel has first sheet hidden.
            ExcelReaderOptions tempQualifier = new ExcelReaderOptions { HeaderRowIndex = 1, SheetIndex = 1, Format = ExcelReaderFormat.Xlsm };
            var dataTable = (DataTable)ExcelReader.GetExcelReader().ToDataTable(@"TestData\KnownEdgeCases.xlsm", tempQualifier);

            // Assert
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

            dt.AddRow(new object[] { "1", "Value of B4", "3", "", "5", "", "7", "", "", "1325,48" });
            dt.AddRow(new object[] { "", "", "3", "", "4", "", "", "False", "", "" });
            dt.AddRow(new object[] { "1", "7", "3", "4", dateValue, "6", "7", "", "1234.4895", "" });

            Assert.NotNull(dataTable);
            Assert.Equal(3, dataTable.Rows.Count);
            DataTableAssert.ColumnsWithDuplication(dataTable, dt, 3);
            DataTableAssert.Rows(dataTable, dt);
        }
    }
}