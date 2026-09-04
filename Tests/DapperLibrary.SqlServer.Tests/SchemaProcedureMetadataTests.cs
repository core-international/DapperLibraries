using System;
using System.Data;
using System.Linq;
using DapperLibrary.Cache;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.SqlServer.Tests;

/// <summary>
/// Functional coverage for the schema listings that only an engine with stored procedures can
/// exercise - ProcedureNames, ParameterNames and ParameterTypes - plus the view and index listings
/// on a second provider, since the readers locate their columns by inspection and a heuristic that
/// only ever ran against SQLite would not be worth much.
/// </summary>
[Collection("Non-Parallel Collection")]
public class SchemaProcedureMetadataTests
{
    private static IDapperContext CreateContext()
    {
        // Schema listings are cached per connection string, and these tests create their objects
        // with raw DDL rather than through the library, which is exactly the case the README calls
        // out as needing a manual eviction.
        CacheUtility.Instance.Clear();
        return MockedSqlDapperContext.GetInstance()!;
    }

    private static void Execute(IDapperContext context, string sql)
    {
        var connection = ((DapperContext)context).CreateConnection();
        if (connection.State != ConnectionState.Open)
        {
            connection.Open();
        }

        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    private static void Drop(IDapperContext context, string kind, string name)
    {
        try
        {
            Execute(context, $"drop {kind} {name}");
        }
        catch (Exception)
        {
            // Best-effort teardown: a test that failed before creating the object must not have its
            // real failure masked by the cleanup.
        }
    }

    [Fact]
    public void ProcedureNames_ReturnsTheStoredProceduresOfTheDatabase()
    {
        // Arrange
        using var context = CreateContext();
        Drop(context, "procedure", "spSchemaListingA");
        Drop(context, "procedure", "spSchemaListingB");
        Execute(context, "create procedure spSchemaListingA as select 1");
        Execute(context, "create procedure spSchemaListingB as select 2");

        try
        {
            // Act
            var procedureNames = context.Schema.ProcedureNames;

            // Assert
            Assert.Contains("spSchemaListingA", procedureNames);
            Assert.Contains("spSchemaListingB", procedureNames);
        }
        finally
        {
            Drop(context, "procedure", "spSchemaListingA");
            Drop(context, "procedure", "spSchemaListingB");
        }
    }

    [Fact]
    public void ProcedureNames_DoesNotReturnFunctions()
    {
        // Arrange - SQL Server reports functions in the same collection as procedures, the way it
        // reports views in the same collection as tables.
        using var context = CreateContext();
        Drop(context, "function", "fnSchemaListing");
        Drop(context, "procedure", "spSchemaListingWithFunction");
        Execute(context, "create function fnSchemaListing() returns int as begin return 1 end");
        Execute(context, "create procedure spSchemaListingWithFunction as select 1");

        try
        {
            // Act
            var procedureNames = context.Schema.ProcedureNames;

            // Assert
            Assert.Contains("spSchemaListingWithFunction", procedureNames);
            Assert.DoesNotContain("fnSchemaListing", procedureNames);
        }
        finally
        {
            Drop(context, "function", "fnSchemaListing");
            Drop(context, "procedure", "spSchemaListingWithFunction");
        }
    }

    [Fact]
    public void ParameterNames_ReturnsTheParametersInDeclarationOrder()
    {
        // Arrange
        using var context = CreateContext();
        Drop(context, "procedure", "spSchemaListingParameters");
        Execute(context,
            "create procedure spSchemaListingParameters @CustomerId int, @Placed datetime, @Note nvarchar(50) " +
            "as select @CustomerId");

        try
        {
            // Act
            var parameterNames = context.Schema.ParameterNames["spSchemaListingParameters"];

            // Assert
            Assert.Equal(new[] { "@CustomerId", "@Placed", "@Note" }, parameterNames);
        }
        finally
        {
            Drop(context, "procedure", "spSchemaListingParameters");
        }
    }

    [Fact]
    public void ParameterTypes_ReturnsTheClrTypesOfTheParameters()
    {
        // Arrange - one parameter per shape the reverse type map has to get right: an integral, a
        // date, a string, a bit and a decimal.
        using var context = CreateContext();
        Drop(context, "procedure", "spSchemaListingTypes");
        Execute(context,
            "create procedure spSchemaListingTypes @Id int, @Placed datetime, @Note nvarchar(50), " +
            "@Active bit, @Total decimal(18,2) as select @Id");

        try
        {
            // Act
            var parameterTypes = context.Schema.ParameterTypes["spSchemaListingTypes"];

            // Assert
            Assert.Equal(
                new[] { typeof(int), typeof(DateTime), typeof(string), typeof(bool), typeof(decimal) },
                parameterTypes);
        }
        finally
        {
            Drop(context, "procedure", "spSchemaListingTypes");
        }
    }

    [Fact]
    public void ParameterNamesAndParameterTypes_ArePositionAligned()
    {
        // Arrange
        using var context = CreateContext();
        Drop(context, "procedure", "spSchemaListingAligned");
        Execute(context,
            "create procedure spSchemaListingAligned @First bigint, @Second nvarchar(10) as select @First");

        try
        {
            // Act
            var parameterNames = context.Schema.ParameterNames["spSchemaListingAligned"];
            var parameterTypes = context.Schema.ParameterTypes["spSchemaListingAligned"];

            // Assert - the two arrays are read separately, so nothing but the shared row selection
            // keeps position n of one describing position n of the other.
            Assert.Equal(parameterNames.Length, parameterTypes.Length);
            Assert.Equal(typeof(long), parameterTypes[Array.IndexOf(parameterNames, "@First")]);
            Assert.Equal(typeof(string), parameterTypes[Array.IndexOf(parameterNames, "@Second")]);
        }
        finally
        {
            Drop(context, "procedure", "spSchemaListingAligned");
        }
    }

    [Fact]
    public void ParameterNames_ForAProcedureWithoutParameters_ReturnsEmpty()
    {
        // Arrange
        using var context = CreateContext();
        Drop(context, "procedure", "spSchemaListingNoParameters");
        Execute(context, "create procedure spSchemaListingNoParameters as select 1");

        try
        {
            // Act
            var parameterNames = context.Schema.ParameterNames["spSchemaListingNoParameters"];

            // Assert
            Assert.Empty(parameterNames);
        }
        finally
        {
            Drop(context, "procedure", "spSchemaListingNoParameters");
        }
    }

    [Fact]
    public void ParameterNamesAndTypes_ForAProcedureThatDoesNotExist_ReturnEmpty()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var parameterNames = context.Schema.ParameterNames["spSchemaListingMissing"];
        var parameterTypes = context.Schema.ParameterTypes["spSchemaListingMissing"];

        // Assert
        Assert.Empty(parameterNames);
        Assert.Empty(parameterTypes);
    }

    [Fact]
    public void TableNamesAndViewNames_AreDisjointOnAnEngineThatListsViewsAsTables()
    {
        // Arrange - SQL Server's Tables collection contains views too, which is the case that makes
        // the view filter in TableNames load-bearing.
        using var context = CreateContext();
        Drop(context, "view", "vSchemaListing");
        Execute(context, "if object_id('SchemaListingBase') is null " +
                         "create table SchemaListingBase (Id int not null primary key, City nvarchar(50))");
        Execute(context, "create view vSchemaListing as select Id from SchemaListingBase");

        try
        {
            // Act
            var tableNames = context.Schema.TableNames;
            var viewNames = context.Schema.ViewNames;

            // Assert
            Assert.Contains("SchemaListingBase", tableNames);
            Assert.DoesNotContain("vSchemaListing", tableNames);
            Assert.Contains("vSchemaListing", viewNames);
            Assert.DoesNotContain("SchemaListingBase", viewNames);
        }
        finally
        {
            Drop(context, "view", "vSchemaListing");
            Drop(context, "table", "SchemaListingBase");
        }
    }

    [Fact]
    public void ViewColumnNames_ReturnsTheColumnsOfTheView()
    {
        // Arrange
        using var context = CreateContext();
        Drop(context, "view", "vSchemaListingColumns");
        Execute(context, "if object_id('SchemaListingColumnBase') is null " +
                         "create table SchemaListingColumnBase (Id int not null primary key, City nvarchar(50))");
        Execute(context,
            "create view vSchemaListingColumns as select City as Town, Id as Key_ from SchemaListingColumnBase");

        try
        {
            // Act
            var columnNames = context.Schema.ViewColumnNames["vSchemaListingColumns"];

            // Assert
            Assert.Equal(new[] { "Town", "Key_" }, columnNames);
        }
        finally
        {
            Drop(context, "view", "vSchemaListingColumns");
            Drop(context, "table", "SchemaListingColumnBase");
        }
    }

    [Fact]
    public void IndexNamesAndIndexColumnNames_ReadTheIndexesOfATable()
    {
        // Arrange
        using var context = CreateContext();
        Execute(context, "if object_id('SchemaListingIndexed') is null " +
                         "create table SchemaListingIndexed (Id int not null primary key, City nvarchar(50), " +
                         "Name nvarchar(50))");
        Execute(context, "if not exists (select 1 from sys.indexes where name = 'IX_SchemaListing_CityName') " +
                         "create index IX_SchemaListing_CityName on SchemaListingIndexed (City, Name)");

        try
        {
            // Act
            var indexNames = context.Schema.IndexNames["SchemaListingIndexed"];
            var columnNames = context.Schema.IndexColumnNames["SchemaListingIndexed", "IX_SchemaListing_CityName"];

            // Assert
            Assert.Contains("IX_SchemaListing_CityName", indexNames);
            Assert.Equal(new[] { "City", "Name" }, columnNames);
        }
        finally
        {
            Drop(context, "table", "SchemaListingIndexed");
        }
    }

    [Fact]
    public void ProcedureNames_OnANamedConnection_ReturnsTheProceduresOfThatConnection()
    {
        // Arrange
        using var context = CreateContext();
        Drop(context, "procedure", "spSchemaListingNamed");
        Execute(context, "create procedure spSchemaListingNamed as select 1");

        try
        {
            // Act
            var procedureNames = context[context.ConnectionStringToRead].Schema.ProcedureNames;

            // Assert
            Assert.Contains("spSchemaListingNamed", procedureNames);
        }
        finally
        {
            Drop(context, "procedure", "spSchemaListingNamed");
        }
    }
}
