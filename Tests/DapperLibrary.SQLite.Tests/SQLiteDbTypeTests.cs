using System.Data;
using DapperLibrary.SQLite.DbContexts;
using Xunit;

namespace DapperLibrary.SQLite.Tests;

public class SQLiteDbTypeTests
{
    [Theory]
    [InlineData(SQLiteDbType.Binary, DbType.Binary)]
    [InlineData(SQLiteDbType.Bit, DbType.Boolean)]
    [InlineData(SQLiteDbType.Blob, DbType.Object)]
    [InlineData(SQLiteDbType.Byte, DbType.Byte)]
    [InlineData(SQLiteDbType.Date, DbType.Date)]
    [InlineData(SQLiteDbType.DateTime, DbType.DateTime)]
    [InlineData(SQLiteDbType.Decimal, DbType.Decimal)]
    [InlineData(SQLiteDbType.Double, DbType.Double)]
    [InlineData(SQLiteDbType.Enum, DbType.Int32)]
    [InlineData(SQLiteDbType.Float, DbType.Single)]
    [InlineData(SQLiteDbType.Geometry, DbType.Object)]
    [InlineData(SQLiteDbType.Guid, DbType.Guid)]
    [InlineData(SQLiteDbType.Int16, DbType.Int16)]
    [InlineData(SQLiteDbType.Int24, DbType.Int16)]
    [InlineData(SQLiteDbType.Int32, DbType.Int32)]
    [InlineData(SQLiteDbType.Int64, DbType.Int64)]
    [InlineData(SQLiteDbType.LongBlob, DbType.Object)]
    [InlineData(SQLiteDbType.LongText, DbType.String)]
    [InlineData(SQLiteDbType.MediumBlob, DbType.Object)]
    [InlineData(SQLiteDbType.MediumText, DbType.String)]
    [InlineData(SQLiteDbType.Newdate, DbType.DateTime)]
    [InlineData(SQLiteDbType.NewDecimal, DbType.Decimal)]
    [InlineData(SQLiteDbType.Set, DbType.Int32)]
    [InlineData(SQLiteDbType.String, DbType.String)]
    [InlineData(SQLiteDbType.Text, DbType.String)]
    [InlineData(SQLiteDbType.Time, DbType.Time)]
    [InlineData(SQLiteDbType.Timestamp, DbType.DateTimeOffset)]
    [InlineData(SQLiteDbType.TinyBlob, DbType.Object)]
    [InlineData(SQLiteDbType.TinyText, DbType.String)]
    [InlineData(SQLiteDbType.UByte, DbType.UInt16)]
    [InlineData(SQLiteDbType.UInt16, DbType.UInt16)]
    [InlineData(SQLiteDbType.UInt24, DbType.UInt16)]
    [InlineData(SQLiteDbType.UInt32, DbType.UInt32)]
    [InlineData(SQLiteDbType.UInt64, DbType.UInt64)]
    [InlineData(SQLiteDbType.VarBinary, DbType.Object)]
    [InlineData(SQLiteDbType.VarChar, DbType.String)]
    [InlineData(SQLiteDbType.VarString, DbType.String)]
    [InlineData(SQLiteDbType.Year, DbType.Int32)]
    public void SQLiteDbType_ShouldMapToCorrectDbType(SQLiteDbType sqliteDbType, DbType expectedDbType)
    {
        // Arrange & Act & Assert
        Assert.Equal((DbType)sqliteDbType, expectedDbType);
    }
}