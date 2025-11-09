using System.Data;
using System.Globalization;
using DapperLibrary.Data.Manipulation;
using Xunit;

#pragma warning disable

namespace DapperLibrary.Tests.Internals;

public class DataColumnTypeInfererTests
{
    [Fact]
    public void InferColumnType_BoolColumn()
    {
        var table = CreateTable("A", "true", "false", "True");

        var result = DataColumnTypeInferer.InferColumnType(table, "A");

        Assert.Equal(typeof(bool), result.DataType);
    }

    [Fact]
    public void InferColumnType_ColumnDoesNotExist_Throws()
    {
        var table = new DataTable();
        table.Columns.Add("X");

        Assert.Throws<ArgumentException>(() =>
            DataColumnTypeInferer.InferColumnType(table, "Y"));
    }

    [Fact]
    public void InferColumnType_DateTimeColumn()
    {
        var table = CreateTable("A", "2024-01-01", "2025-12-31");

        var result = DataColumnTypeInferer.InferColumnType(table, "A");

        Assert.Equal(typeof(DateTime), result.DataType);
    }

    [Fact]
    public void InferColumnType_Decimal_WithCulture()
    {
        var culture = new CultureInfo("it-IT");
        var table = CreateTable("A", "12,5", "3,1");

        var result = DataColumnTypeInferer.InferColumnType(table, "A", culture);

        Assert.Equal(typeof(decimal), result.DataType);
    }

    [Fact]
    public void InferColumnType_DecimalColumn()
    {
        var table = CreateTable("A", "12.5", "3.14159");

        var result = DataColumnTypeInferer.InferColumnType(table, "A");

        Assert.Equal(typeof(decimal), result.DataType);
    }

    [Fact]
    public void InferColumnType_IntColumn()
    {
        var table = CreateTable("A", "1", "-10", "42");

        var result = DataColumnTypeInferer.InferColumnType(table, "A");

        Assert.Equal(typeof(int), result.DataType);
    }

    [Fact]
    public void InferColumnType_LongColumn()
    {
        var table = CreateTable("A", "2147483648", "-9223372036854775808");

        var result = DataColumnTypeInferer.InferColumnType(table, "A");

        Assert.Equal(typeof(long), result.DataType);
    }

    [Fact]
    public void InferColumnType_MixedNumericAndText_ForcesString()
    {
        var table = CreateTable("A", "123", "abc");

        var result = DataColumnTypeInferer.InferColumnType(table, "A");

        Assert.Equal(typeof(string), result.DataType);
    }

    [Fact]
    public void InferColumnType_OnlyNullsAndNotEmptyStrings_ReturnsStringWith50()
    {
        var table = CreateTable("A", null, "", " A  ");

        var result = DataColumnTypeInferer.InferColumnType(table, "A");

        Assert.Equal(typeof(string), result.DataType);
        Assert.Equal(50, result.StringLength);
    }

    [Fact]
    public void InferColumnType_StringFallback_SetsRoundedLength()
    {
        var table = CreateTable(
            "A",
            "abc",
            new string('x', 51) // forces rounding
        );

        var result = DataColumnTypeInferer.InferColumnType(table, "A");

        Assert.Equal(typeof(string), result.DataType);
        Assert.Equal(100, result.StringLength);
    }

    [Fact]
    public void InferColumnType_TableIsNull_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            DataColumnTypeInferer.InferColumnType(null, "A"));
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