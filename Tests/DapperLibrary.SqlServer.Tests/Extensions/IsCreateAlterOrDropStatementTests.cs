using System.Data.Common;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;
using NSubstitute;
using Xunit;

namespace DapperLibrary.SqlServer.Tests.Extensions;

[Collection("Non-Parallel Collection")]
public class IsCreateAlterOrDropStatementTests
{
    private static DbCommand CreateCommand(string sql)
    {
        var cmd = Substitute.For<DbCommand>();
        cmd.CommandText.Returns(sql);
        return cmd;
    }

    [Theory]
    [InlineData("[", "]")]
    [InlineData("\"", "\"")]
    [InlineData("`", "`")]
    public void CreateTable_WithDifferentDelimiters_ReturnsTableName(string begin, string end)
    {
        var dbModel = Substitute.For<IDatabaseModel>();
        dbModel.BeginDelimiter.Returns(begin);
        dbModel.EndDelimiter.Returns(end);

        var context = Substitute.For<IDapperContext>();
        context.DatabaseModel.Returns(dbModel);

        var cmd = CreateCommand($"CREATE TABLE {begin}MyTable{end} (Id INT)");

        var result = context.IsCreateAlterOrDropStatement(cmd);

        Assert.True(result == "MyTable");
    }

    [Theory]
    [InlineData("[", "]")]
    [InlineData("\"", "\"")]
    [InlineData("`", "`")]
    public void CreateOrAlterView_WithSchemaAndDelimiters_ReturnsViewName(string begin, string end)
    {
        var dbModel = Substitute.For<IDatabaseModel>();
        dbModel.BeginDelimiter.Returns(begin);
        dbModel.EndDelimiter.Returns(end);

        var context = Substitute.For<IDapperContext>();
        context.DatabaseModel.Returns(dbModel);

        var cmd = CreateCommand(
            $"CREATE OR ALTER VIEW {begin}dbo{end}.{begin}MyView{end} AS SELECT 1");

        var result = context.IsCreateAlterOrDropStatement(cmd);

        Assert.True(result == "MyView");
    }

    [Theory]
    [InlineData("CREATE", "TABLE")]
    [InlineData("ALTER", "TABLE")]
    [InlineData("DROP", "VIEW")]
    [InlineData("CREATE OR ALTER", "VIEW")]
    public void WorksWithUnquotedIdentifiers(string action, string objType)
    {
        var dbModel = Substitute.For<IDatabaseModel>();
        dbModel.BeginDelimiter.Returns("[");
        dbModel.EndDelimiter.Returns("]");

        var context = Substitute.For<IDapperContext>();
        context.DatabaseModel.Returns(dbModel);

        var sql = $"{action} {objType} dbo.MyObject";
        var cmd = CreateCommand(sql);

        var result = context.IsCreateAlterOrDropStatement(cmd);

        Assert.True(result == "MyObject");
    }

    [Theory]
    [InlineData("DROP TABLE IF EXISTS [OldTable]", "OldTable")]
    [InlineData("DROP VIEW IF EXISTS [OldView]", "OldView")]
    public void DropIfExists_RecognizesTableOrView(string sql, string expected)
    {
        var dbModel = Substitute.For<IDatabaseModel>();
        dbModel.BeginDelimiter.Returns("[");
        dbModel.EndDelimiter.Returns("]");

        var context = Substitute.For<IDapperContext>();
        context.DatabaseModel.Returns(dbModel);

        var cmd = CreateCommand(sql);

        var result = context.IsCreateAlterOrDropStatement(cmd);

        Assert.True(result == expected);
    }

    [Fact]
    public void NonCreateAlterDropStatement_ReturnsNull()
    {
        var dbModel = Substitute.For<IDatabaseModel>();
        dbModel.BeginDelimiter.Returns("[");
        dbModel.EndDelimiter.Returns("]");

        var context = Substitute.For<IDapperContext>();
        context.DatabaseModel.Returns(dbModel);

        var cmd = CreateCommand("SELECT * FROM [Table]");

        var result = context.IsCreateAlterOrDropStatement(cmd);

        Assert.True(result == null);
    }

    [Theory]
    [InlineData("[", "]")]
    [InlineData("\"", "\"")]
    [InlineData("`", "`")]
    public void SchemaDelimitedAndTableDelimited_AllCases(string begin, string end)
    {
        var dbModel = Substitute.For<IDatabaseModel>();
        dbModel.BeginDelimiter.Returns(begin);
        dbModel.EndDelimiter.Returns(end);

        var context = Substitute.For<IDapperContext>();
        context.DatabaseModel.Returns(dbModel);

        var cmd = CreateCommand($"ALTER TABLE {begin}myschema{end}.{begin}MyTable{end} ADD COLUMN X INT");

        var result = context.IsCreateAlterOrDropStatement(cmd);

        Assert.True(result == "MyTable");
    }
}