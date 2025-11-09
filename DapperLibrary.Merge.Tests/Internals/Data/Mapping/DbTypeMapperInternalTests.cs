using System.Data;
using DapperLibrary.Data.Mapping;
using DapperLibrary.Interfaces.Data;

namespace DapperLibrary.Merge.Tests.Data.Mapping;

public class DbTypeMapperInternalTests
{
    private readonly IDbTypeMapper _mapper = DbTypeMapper.Instance;

    private enum TestEnum { A = 1, B = 2 }

    [Fact]
    public void Find_ByType_Returns_Int_Mapping()
    {
        var entry = _mapper.Find(typeof(int));
        Assert.NotNull(entry);
        Assert.Equal(DbType.Int32, entry.DbType);
        Assert.Equal(SqlDbType.Int, entry.SqlDbType);
        Assert.Equal(typeof(int), entry.Type);
    }

    [Fact]
    public void Find_ByDbType_Returns_Correct_Type()
    {
        var entry = _mapper.Find(DbType.Boolean);
        Assert.NotNull(entry);
        Assert.Equal(typeof(bool), entry.Type);
        Assert.Equal(SqlDbType.Bit, entry.SqlDbType);
    }

    [Fact]
    public void ToDbType_FromSqlDbType_Returns_DbType()
    {
        var dbType = _mapper.ToDbType(SqlDbType.Int);
        Assert.Equal(DbType.Int32, dbType);
    }

    [Fact]
    public void ToSqlDbType_FromType_Returns_SqlDbType()
    {
        var sqlDbType = _mapper.ToSqlDbType(typeof(string));
        Assert.Equal(SqlDbType.VarChar, sqlDbType);
    }

    [Fact]
    public void ToNetType_FromDbType_Returns_Type_And_DateTimeOffsetOut_IsEmpty()
    {
        var type = _mapper.ToNetType(DbType.DateTime, out var dateTimeOffsetType);
        Assert.Equal(typeof(DateTime), type);
        Assert.Equal(string.Empty, dateTimeOffsetType);
    }

    [Fact]
    public void ToNetType_FromSqlDbType_Returns_Type()
    {
        var type = _mapper.ToNetType(SqlDbType.VarChar);
        Assert.Equal(typeof(string), type);
    }

    [Fact]
    public void Enum_Is_Treated_As_Int_Type()
    {
        var entry = _mapper.Find(typeof(TestEnum));
        Assert.NotNull(entry);
        // Enums are mapped to int in the mapper implementation
        Assert.Equal(typeof(int), entry.Type);
        Assert.Equal(DbType.Int32, entry.DbType);
        Assert.Equal(SqlDbType.Int, entry.SqlDbType);
    }

    [Fact]
    public void Unsupported_Type_Throws_ApplicationException_For_ToDbType()
    {
        Assert.Throws<ApplicationException>(() => _mapper.ToDbType(typeof(Uri)));
    }

    [Fact]
    public void Unsupported_Type_Throws_ApplicationException_For_ToSqlDbType()
    {
        Assert.Throws<ApplicationException>(() => _mapper.ToSqlDbType(typeof(Uri)));
    }
}