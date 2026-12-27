using System.Globalization;
using DapperLibrary.DbContexts;
using DapperLibrary.Factory;
using DapperLibrary.Firebird.DbContexts;
using DapperLibrary.MySql.DbContexts;
using DapperLibrary.Oracle.DbContexts;
using DapperLibrary.Postgres.DbContexts;
using FirebirdSql.Data.FirebirdClient;
using MySql.Data.MySqlClient;
using Npgsql;
using Oracle.ManagedDataAccess.Client;
using Xunit;

namespace DapperLibrary.Docker.Tests;

/// <summary>The formats the <c>Use</c> methods set. Creating a context does not connect to the database.</summary>
public class DatetimeLiteralTests
{
    // A culture that separates hours and minutes with a dot, and one whose calendar counts other years.
    [Theory]
    [InlineData("en-US")]
    [InlineData("fi-FI")]
    [InlineData("th-TH")]
    public void FormatDatetimeAsString_IsTheSameInEveryCulture(string culture)
    {
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture, false);
            var value = new DateTime(2024, 2, 6, 23, 5, 9, 120);

            MySqlDapperContext.UseOnce("Server=unused", typeof(MySqlConnection).Namespace!);
            AssertLiteral("STR_TO_DATE('2024-02-06 23:05:09', '%Y-%m-%d %H:%i:%s')", value);

            OracleDapperContext.UseOnce("Server=unused", typeof(OracleConnection).Namespace!);
            AssertLiteral("TO_DATE('2024-02-06 23:05:09', 'YYYY-MM-DD HH24:MI:SS')", value);

            PostgresDapperContext.UseOnce("Server=unused", typeof(NpgsqlConnection).Namespace!);
            AssertLiteral("TIMESTAMP '2024-02-06 23:05:09.120'", value);

            FirebirdDapperContext.UseOnce("Server=unused", typeof(FbConnection).Namespace!);
            AssertLiteral("TIMESTAMP '2024-02-06 23:05:09'", value);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    private static void AssertLiteral(string expected, DateTime value)
    {
        using var context = DapperContextFactory.Instance.CreateDapperContext();

        Assert.Equal(expected, context!.DatabaseModel.FormatDatetimeAsString!(value));
    }
}
