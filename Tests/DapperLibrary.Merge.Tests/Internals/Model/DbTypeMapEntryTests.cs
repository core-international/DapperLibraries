using DapperLibrary.Model;
using DbType = System.Data.DbType;
using SqlDbType = System.Data.SqlDbType;

namespace DapperLibrary.Merge.Tests.Model;

public class DbTypeMapEntryTests
{
    [Fact]
    public void Constructor_AssignsTypeCorrectly()
    {
        var entry = new DbTypeMapEntry(typeof(string), DbType.String, SqlDbType.VarChar);

        Assert.Equal(typeof(string), entry.Type);
    }

    [Fact]
    public void Constructor_AssignsDbTypeCorrectly()
    {
        var entry = new DbTypeMapEntry(typeof(int), DbType.Int32, SqlDbType.Int);

        Assert.Equal(DbType.Int32, entry.DbType);
    }

    [Fact]
    public void Constructor_AssignsSqlDbTypeCorrectly()
    {
        var entry = new DbTypeMapEntry(typeof(DateTime), DbType.DateTime, SqlDbType.DateTime);

        Assert.Equal(SqlDbType.DateTime, entry.SqlDbType);
    }

    [Fact]
    public void Constructor_AssignsAllFieldsCorrectly()
    {
        var type = typeof(Guid);
        var db = DbType.Guid;
        var sql = SqlDbType.UniqueIdentifier;

        var entry = new DbTypeMapEntry(type, db, sql);

        Assert.Equal(type, entry.Type);
        Assert.Equal(db, entry.DbType);
        Assert.Equal(sql, entry.SqlDbType);
    }

    [Fact]
    public void Fields_AreMutable()
    {
        var entry = new DbTypeMapEntry(typeof(string), DbType.String, SqlDbType.VarChar)
        {
            Type = typeof(int),
            DbType = DbType.Int32,
            SqlDbType = SqlDbType.Int
        };

        Assert.Equal(typeof(int), entry.Type);
        Assert.Equal(DbType.Int32, entry.DbType);
        Assert.Equal(SqlDbType.Int, entry.SqlDbType);
    }
}