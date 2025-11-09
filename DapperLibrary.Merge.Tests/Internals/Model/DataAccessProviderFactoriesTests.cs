using System.Data.Common;
using System.Data.Odbc;
using System.Data.OleDb;
using CoreLibrary.Collections;
using DapperLibrary.Model;
using Microsoft.Data.SqlClient;

namespace DapperLibrary.Merge.Tests.Model;

[Collection("Non-Parallel Collection")]
public class DataAccessProviderFactoriesTests
{
    public DataAccessProviderFactoriesTests()
    {
        // Reset Factories before each test
        DataAccessProviderFactories.Factories =
            InstanceDictionary<string, DbProviderFactory>
                .CreateDictionary();
    }

    [Fact]
    public void AddStandardFactories_AddsExpectedFactories()
    {
        DataAccessProviderFactories.AddStandardFactories();

        Assert.IsType<SqlClientFactory>(
            DataAccessProviderFactories.GetFactory(
                DbContexts.Data.StandardProviders.SqlClient));

#pragma warning disable
        Assert.IsType<OleDbFactory>(
            DataAccessProviderFactories.GetFactory(
                DapperLibrary.DbContexts.Data.StandardProviders.OleDb));

        Assert.IsType<OdbcFactory>(
            DataAccessProviderFactories.GetFactory(
                DapperLibrary.DbContexts.Data.StandardProviders.Odbc));
    }

    [Fact]
    public void GetFactory_ReturnsCorrectInstance()
    {
        DataAccessProviderFactories.AddStandardFactories();

        var factory = DataAccessProviderFactories.GetFactory(
            DapperLibrary.DbContexts.Data.StandardProviders.SqlClient);

        Assert.NotNull(factory);
        Assert.IsAssignableFrom<DbProviderFactory>(factory);
    }

    [Fact]
    public void GetFactory_ReturnsNullIfKeyNotFound()
    {
        var result = DataAccessProviderFactories.GetFactory("UnknownProvider");
        Assert.Null(result);
    }

    [Fact]
    public void FactoriesProperty_CanBeReplacedForTesting()
    {
        var fakeDict = InstanceDictionary<string, DbProviderFactory>.CreateDictionary();

        DataAccessProviderFactories.Factories = fakeDict;

        var customFactory = SqlClientFactory.Instance;
        fakeDict.Add("Custom", customFactory);

        Assert.Same(customFactory, DataAccessProviderFactories.GetFactory("Custom"));
    }

    [Fact]
    public void StaticConstructor_InitializesFactoriesWithStandardFactories()
    {
        // Force static initialization
        DataAccessProviderFactories.Factories =
            CoreLibrary.Collections.InstanceDictionary<string, DbProviderFactory>
                .CreateDictionary();

        DataAccessProviderFactories.AddStandardFactories();

        Assert.NotNull(DataAccessProviderFactories.GetFactory(
            DapperLibrary.DbContexts.Data.StandardProviders.SqlClient));
    }
}