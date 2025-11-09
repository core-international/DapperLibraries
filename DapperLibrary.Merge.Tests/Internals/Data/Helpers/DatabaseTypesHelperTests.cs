using System.Data;
using System.Data.Odbc;
using System.Data.OleDb;
using DapperLibrary.Data;
using DapperLibrary.Data.Helpers;
using DapperLibrary.Data.Mapping;
using DapperLibrary.Merge.Tests.TestModels;
using DapperLibrary.Model;
using DapperLibrary.SqlServer.DbContexts;
using NSubstitute;

namespace DapperLibrary.Merge.Tests.Data.Helpers;

public class DatabaseTypesHelperTests
{
    private (DatabaseTypesHelper helper, IDatabaseModel model) Create(string providerNamespace)
    {
        var context = Substitute.ForPartsOf<TestDapperContext>();
        var factory = Substitute.For<IProviderFactory>();
        var model = new SqlDatabaseModel();

        factory.ProviderTypeNamespace.Returns(providerNamespace);
        context.Factory.Returns(factory);

        context.DatabaseModel = model;

        return (new DatabaseTypesHelper(context), model);
    }

    [Fact]
    public void MaxLength_ReturnsSqlClient_MAX()
    {
        var (helper, model) = Create(StandardProviders.SqlClient);

        Assert.Equal("MAX", helper.MaxLength);
    }

    [Fact]
    public void MaxLength_Returns1000_ForOleDb()
    {
        var (helper, model) = Create(StandardProviders.OleDb);
        Assert.Equal("1000", helper.MaxLength);
    }

    [Fact]
    public void MaxLength_Returns1000_ForOdbc()
    {
        var (helper, model) = Create(StandardProviders.Odbc);
        Assert.Equal("1000", helper.MaxLength);
    }

    [Fact]
    public void MaxLength_ReturnsDatabaseModel_WhenNotStandard()
    {
        var (helper, model) = Create("Custom.Provider");
        Assert.Equal(model.Max, helper.MaxLength);
    }

    [Fact]
    public void GuidType_ForSqlClient_ReturnsUniqueIdentifier()
    {
        var (helper, model) = Create(StandardProviders.SqlClient);
        Assert.Equal(nameof(SqlDbType.UniqueIdentifier), helper.Guid);
    }

    [Fact]
    public void GuidType_ForOleDb_ReturnsFixedLength32()
    {
        var (helper, _) = Create(StandardProviders.OleDb);
        Assert.Equal("Char(32)", helper.Guid);
    }

    [Fact]
    public void ShortType_ReturnsCorrectEnum_ForSqlClient()
    {
        var (helper, _) = Create(StandardProviders.SqlClient);
        Assert.Equal(SqlDbType.SmallInt, helper.Int16);
    }

    [Fact]
    public void ShortType_ReturnsCorrectEnum_ForOdbc()
    {
        var (helper, _) = Create(StandardProviders.Odbc);
        Assert.Equal(OdbcType.SmallInt, helper.Int16);
    }

    [Fact]
    public void ShortType_ReturnsCorrectEnum_ForOleDb()
    {
        var (helper, _) = Create(StandardProviders.OleDb);
#pragma warning disable CA1416
        Assert.Equal(OleDbType.SmallInt, helper.Int16);
#pragma warning restore CA1416
    }

    [Fact]
    public void DotNetToDbTypeInternal_Maps_Int_To_IntType()
    {
        var (helper, model) = Create("Custom.Provider");

        helper.DotNetToDbTypeInternal(typeof(int),
            out var requiresSerialize,
            out var resultEnum,
            out var dtoType);

        Assert.False(requiresSerialize);
        Assert.Equal(model.EnumTypes.Int32, resultEnum);
    }

    [Fact]
    public void DotNetToDbTypeInternal_Maps_String_To_StringType()
    {
        var (helper, model) = Create("Custom.Provider");

        helper.DotNetToDbTypeInternal(typeof(string),
            out var requiresSerialize,
            out var resultEnum,
            out var dtoType);

        Assert.False(requiresSerialize);
        Assert.Equal(model.EnumTypes.VarChar, resultEnum);
    }

    [Fact]
    public void DotNetToDbTypeInternal_Maps_DateTimeOffset()
    {
        var (helper, model) = Create("Custom.Provider");

        helper.DotNetToDbTypeInternal(typeof(DateTimeOffset),
            out var requiresSerialize,
            out var resultEnum,
            out var dtoType);

        Assert.False(requiresSerialize);
        Assert.Equal(model.EnumTypes.DateTimeOffset, resultEnum);
        Assert.Equal("datetimeoffset", dtoType);
    }

    [Fact]
    public void DotNetToDbTypeInternal_UnknownType_SetsRequiresSerialize()
    {
        var (helper, model) = Create("Custom.Provider");

        helper.DotNetToDbTypeInternal(typeof(DatabaseTypesHelperTests),
            out var requiresSerialize,
            out var resultEnum,
            out var dtoType);

        Assert.True(requiresSerialize);
        Assert.Null(resultEnum);
    }
}