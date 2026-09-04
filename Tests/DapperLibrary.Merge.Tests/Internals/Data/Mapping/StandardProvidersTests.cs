using System.Data;
using System.Data.Odbc;
using System.Data.OleDb;
using DapperLibrary.Data;
using DapperLibrary.Data.Mapping;
using DapperLibrary.Merge.Tests.TestModels;
using NSubstitute;

namespace DapperLibrary.Merge.Tests.Data.Mapping;

public class StandardProvidersTests
{
    [Fact]
    public void Constants_AreExpected()
    {
        Assert.Equal("System.Data.Odbc", StandardProviders.Odbc);
        Assert.Equal("System.Data.OleDb", StandardProviders.OleDb);
        Assert.Equal("System.Data.SqlClient", StandardProviders.SqlClient);
    }

    [Fact]
    public void StandardDatabaseTypes_Returns_Correct_Type_For_Providers()
    {
        var standardProviders = new StandardProviders();
        Assert.True(standardProviders.StandardDatabaseTypes(StandardProviders.SqlClient, out var t1));
        Assert.Equal(typeof(SqlDbType), t1);

        Assert.True(standardProviders.StandardDatabaseTypes(StandardProviders.OleDb, out var t2));
        Assert.Equal(typeof(OleDbType), t2);

        Assert.True(standardProviders.StandardDatabaseTypes(StandardProviders.Odbc, out var t3));
        Assert.Equal(typeof(OdbcType), t3);
    }

    [Fact]
    public void StandardBigInt_Returns_Correct_Enum_Per_Provider()
    {
        var factory = Substitute.For<IProviderFactory>();
        var ctx = Substitute.ForPartsOf<TestDapperContext>();
        ctx.Factory.Returns(factory);

        factory.ProviderTypeNamespace.Returns(StandardProviders.SqlClient);
        var standardProviders = new StandardProviders();
        Assert.True(standardProviders.StandardBigInt(out var sqlEnum, ctx));
        Assert.Equal(SqlDbType.BigInt, sqlEnum);

        factory.ProviderTypeNamespace.Returns(StandardProviders.OleDb);
        Assert.True(standardProviders.StandardBigInt(out var oleEnum, ctx));
#pragma warning disable CA1416
        Assert.Equal(OleDbType.BigInt, oleEnum);
#pragma warning restore CA1416

        factory.ProviderTypeNamespace.Returns(StandardProviders.Odbc);
        Assert.True(standardProviders.StandardBigInt(out var odbcEnum, ctx));
        Assert.Equal(OdbcType.BigInt, odbcEnum);
    }

    [Fact]
    public void StandardBinary_And_Bool_And_DateTimeOffset_Return_Correct_Values()
    {
        var factory = Substitute.For<IProviderFactory>();
        var ctx = Substitute.ForPartsOf<TestDapperContext>();
        ctx.Factory.Returns(factory);

        factory.ProviderTypeNamespace.Returns(StandardProviders.SqlClient);
        var standardProviders = new StandardProviders();
        Assert.True(standardProviders.StandardBinary(out var sqlBin, ctx));
        Assert.Equal(SqlDbType.Binary, sqlBin);

        Assert.True(standardProviders.StandardBoolType(out var sqlBool, ctx));
        Assert.Equal(SqlDbType.Bit, sqlBool);

        Assert.True(standardProviders.StandardDateTimeOffset(out var dto, ctx));
        Assert.Equal(nameof(DateTimeOffset), dto);
    }

    [Fact]
    public void StandardCastValueToCorrectDatabaseType_Casts_To_Correct_Enum()
    {
        var factory = Substitute.For<IProviderFactory>();
        var ctx = Substitute.ForPartsOf<TestDapperContext>();
        ctx.Factory.Returns(factory);

        factory.ProviderTypeNamespace.Returns(StandardProviders.SqlClient);
        var standardProviders = new StandardProviders();
        Assert.True(standardProviders.StandardCastValueToCorrectDatabaseType((int)SqlDbType.Int, out var sqlEnum, ctx));
        Assert.Equal(SqlDbType.Int, sqlEnum);

        factory.ProviderTypeNamespace.Returns(StandardProviders.Odbc);
        Assert.True(standardProviders.StandardCastValueToCorrectDatabaseType((int)OdbcType.Int, out var odbcEnum, ctx));
        Assert.Equal(OdbcType.Int, odbcEnum);

        factory.ProviderTypeNamespace.Returns(StandardProviders.OleDb);
#pragma warning disable CA1416
        Assert.True(standardProviders.StandardCastValueToCorrectDatabaseType((int)OleDbType.Integer, out var oleEnum, ctx));
        Assert.Equal(OleDbType.Integer, oleEnum);
#pragma warning restore CA1416
    }
}