#pragma warning disable

using System.Data;
using System.Globalization;
using DapperLibrary.Data.Manipulation;
using Xunit;

namespace DapperLibrary.Tests.Internals;

public class SetColumnTypeTests
{
    [Fact]
    public void SetColumnType_ColumnDoesNotExist_Throws()
    {
        var table = new DataTable();
        table.Columns.Add("X");

        Assert.Throws<ArgumentException>(() =>
            DataColumnTypeInferer.SetColumnType(table, "Y"));
    }

    [Fact]
    public void SetColumnType_DateTimeColumn()
    {
        var source = CreateTable("A", "2024-01-01", "2025-12-31");

        var result = DataColumnTypeInferer.SetColumnType(source, "A");

        Assert.Equal(typeof(DateTime), result.Columns["A"].DataType);
        Assert.Equal(new DateTime(2024, 1, 1), result.Rows[0]["A"]);
    }

    [Fact]
    public void SetColumnType_Decimal_WithCulture()
    {
        var culture = new CultureInfo("it-IT");
        var source = CreateTable("A", "1,5", "3,25");

        var result = DataColumnTypeInferer.SetColumnType(source, "A", culture);

        Assert.Equal(typeof(decimal), result.Columns["A"].DataType);
        Assert.Equal(1.5m, result.Rows[0]["A"]);
        Assert.Equal(3.25m, result.Rows[1]["A"]);
    }

    [Fact]
    public void SetColumnType_DoesNotModifyOriginalTable()
    {
        var source = CreateTable("A", "1", "2");

        _ = DataColumnTypeInferer.SetColumnType(source, "A");

        Assert.Equal(typeof(string), source.Columns["A"].DataType);
    }

    [Fact]
    public void SetColumnType_IntColumn_IsConverted()
    {
        var source = CreateTable("A", "1", "42", "-3");

        var result = DataColumnTypeInferer.SetColumnType(source, "A");

        Assert.Equal(typeof(int), result.Columns["A"].DataType);
        Assert.Equal(1, result.Rows[0]["A"]);
        Assert.Equal(42, result.Rows[1]["A"]);
        Assert.Equal(-3, result.Rows[2]["A"]);
    }

    [Fact]
    public void SetColumnType_NullAndEmptyValues_ArePreserved()
    {
        var source = CreateTable("A", null, "", "   ");

        var result = DataColumnTypeInferer.SetColumnType(source, "A");

        Assert.Equal(DBNull.Value, result.Rows[0]["A"]);
        Assert.Equal(DBNull.Value, result.Rows[1]["A"]);
        Assert.Equal(DBNull.Value, result.Rows[2]["A"]);
    }

    [Fact]
    public void SetColumnType_ReturnsNewTable()
    {
        var source = CreateTable("A", "1", "2");

        var result = DataColumnTypeInferer.SetColumnType(source, "A");

        Assert.NotSame(source, result);
    }

    [Fact]
    public void SetColumnType_StringFallback_SetsMaxLength()
    {
        var source = CreateTable(
            "A",
            "abc",
            new string('x', 51));

        var result = DataColumnTypeInferer.SetColumnType(source, "A");

        Assert.Equal(typeof(string), result.Columns["A"].DataType);
        Assert.Equal(100, result.Columns["A"].MaxLength);
    }

    [Fact]
    public void SetColumnType_TableIsNull_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            DataColumnTypeInferer.SetColumnType(null!, "A"));
    }

    private static DataTable CreateTable(string columnName, params string?[] values)
    {
        var table = new DataTable();
        table.Columns.Add(columnName, typeof(string));

        foreach (var value in values)
        {
            var row = table.NewRow();
            row[columnName] = (object?)value ?? DBNull.Value;
            table.Rows.Add(row);
        }

        return table;
    }
}