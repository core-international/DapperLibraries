using System.Data;
using DapperLibrary.StatementBuilder.Tests.Helpers;
using Xunit;

namespace DapperLibrary.StatementBuilder.Tests;

/// <summary>
/// <see cref="MergeCommandBuilder"/> pairs each generated statement with the parameters that go with
/// it, which is the contract the merge engine relies on. Where the generated statement is
/// self-contained it is executed against a real SQLite database here, and the resulting rows are the
/// assertion.
/// </summary>
[Collection("Non-Parallel Collection")]
public class MergeCommandBuilderTests
{
    [Fact]
    public void MakeInsertStatementFromDataRow_ProducesAStatementThatAddsTheRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetMergeCommandBuilder();
        var row = StatementTestDatabase.OrdersShape([4, "Dave", 40]).Rows[0];
        var offset = 0;

        // Act
        var sql = builder.MakeInsertStatementFromDataRow(row, "Orders", ref offset, out var parameters,
            -1, Array.Empty<WritableTuple<string, object>>(), string.Empty);
        db.Execute(sql, row["Id"], row["Customer"], row["Total"]);

        // Assert
        Assert.Equal(3, parameters.Length);
        Assert.Equal(4, db.CountOrders());
        Assert.Equal("Dave", db.ReadOrders().Rows[3]["Customer"]);
    }

    [Fact]
    public void MakeInsertStatementFromDataRow_WithKeyValuePairs_ProducesTheSameStatement()
    {
        // Arrange - the two overloads differ only in how the caller expresses the extra fields.
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetMergeCommandBuilder();
        var row = StatementTestDatabase.OrdersShape([4, "Dave", 40]).Rows[0];
        var pairOffset = 0;
        var keyValueOffset = 0;

        // Act
        var fromPairs = builder.MakeInsertStatementFromDataRow(row, "Orders", ref pairOffset, out _,
            -1, Array.Empty<WritableTuple<string, object>>(), string.Empty);
        var fromKeyValues = builder.MakeInsertStatementFromDataRow(row, "Orders", ref keyValueOffset,
            out var parameters, -1, Array.Empty<KeyValuePair<string, object>>(), string.Empty);

        // Assert
        Assert.Equal(fromPairs, fromKeyValues);
        Assert.Equal(3, parameters.Length);
    }

    [Fact]
    public void MakeUpdateStatementFromDataRow_ProducesAStatementThatChangesTheRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetMergeCommandBuilder();
        var newValues = StatementTestDatabase.OrdersShape([2, "Roberta", 99]).Rows[0];
        var originalValues = StatementTestDatabase.OrdersShape([2, "Bob", 20]).Rows[0];
        var offset = 0;

        // Act
        var sql = builder.MakeUpdateStatementFromDataRow(newValues, originalValues, "Orders",
            new[] { "Id" }, ref offset, out var parameters);
        db.Execute(sql, 2, "Roberta", 99, 2);

        // Assert - three SET values plus the key the row is found by.
        Assert.Equal(4, parameters.Length);
        Assert.Equal("Roberta", db.ReadOrders().Rows[1]["Customer"]);
    }

    [Fact]
    public void MakeDeleteStatementFromDataRow_ProducesAStatementThatRemovesTheRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetMergeCommandBuilder();
        var row = StatementTestDatabase.OrdersShape([2, "Bob", 20]).Rows[0];
        var offset = 0;

        // Act
        var sql = builder.MakeDeleteStatementFromDataRow(row, "Orders", new[] { "Id" },
            out var parameters, ref offset);
        db.Execute(sql, 2);

        // Assert
        Assert.Single(parameters);
        Assert.Equal(2, db.CountOrders());
    }

    [Fact]
    public void MakeInsertStatementFromValues_ProducesAStatementThatAddsTheRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetMergeCommandBuilder();
        var columnValues = new[]
        {
            new WritableTuple<string, object>("Id", 4),
            new WritableTuple<string, object>("Customer", "Dave"),
            new WritableTuple<string, object>("Total", 40)
        };
        var offset = 0;

        // Act
        var sql = builder.MakeInsertStatementFromValues(ref columnValues,
            Array.Empty<WritableTuple<string, object>>(), "Orders", -1, ref offset,
            out var parameters, string.Empty);
        db.Execute(sql, 4, "Dave", 40);

        // Assert
        Assert.Equal(3, parameters.Length);
        Assert.Equal(4, db.CountOrders());
    }

    [Fact]
    public void MakeDeleteStatementFromValues_ProducesAStatementThatRemovesTheRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetMergeCommandBuilder();
        var columnValues = new[] { new WritableTuple<string, object>("Id", 2) };
        var offset = 0;

        // Act
        var sql = builder.MakeDeleteStatementFromValues(columnValues, "Orders", "Orders",
            new[] { "Id" }, out var parameters, ref offset);
        db.Execute(sql, 2);

        // Assert
        Assert.Single(parameters);
        Assert.Equal(2, db.CountOrders());
    }

    [Fact]
    public void MakeUpdateStatementFromValues_ProducesAStatementThatChangesTheRow()
    {
        // Arrange - the columns being written and the columns the row is found by are separate
        // lists here, so only Customer is assigned and only Id is matched on.
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetMergeCommandBuilder();
        var offset = 0;

        // Act
        var sql = builder.MakeUpdateStatementFromValues(new[] { "Customer" },
            new object[] { "Roberta" }, new[] { "Id" }, new[] { "Customer" },
            new Dictionary<string, object> { ["Customer"] = "Bob" }, "Orders", "Orders", ref offset,
            out var parameters);
        db.Execute(sql, "Roberta", 2);

        // Assert
        Assert.Equal(2, parameters.Length);
        var orders = db.ReadOrders();
        Assert.Equal("Alice", orders.Rows[0]["Customer"]);
        Assert.Equal("Roberta", orders.Rows[1]["Customer"]);
    }

    [Fact]
    public void MakeDeleteStatementFromDataReader_ProducesAStatementThatRemovesTheRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetMergeCommandBuilder();
        using var reader = StatementTestDatabase.OrdersShape([2, "Bob", 20]).CreateDataReader();
        reader.Read();

        // Act
        var sql = builder.MakeDeleteStatementFromDataReader(reader, "Orders", "Orders",
            new[] { "Id" }, out var parameters);
        db.Execute(sql, 2);

        // Assert
        Assert.Single(parameters);
        Assert.Equal(DataRowVersion.Original, parameters[0].SourceVersion);
        Assert.Equal(2, db.CountOrders());
    }

    [Fact]
    public void MakeInsertStatementFromDataReader_NamesTheColumnsAndPairsThemWithTheReadersValues()
    {
        // Arrange - this overload builds an "INSERT ... SELECT" whose select list is the parameter
        // names, so the statement is completed by the caller's tail clause rather than run as is.
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetMergeCommandBuilder();
        using var reader = StatementTestDatabase.OrdersShape([4, "Dave", 40]).CreateDataReader();
        reader.Read();
        var insertSql = string.Empty;

        // Act
        var sql = builder.MakeInsertStatementFromDataReader(reader, "Orders", "Orders", ref insertSql,
            out var parameters, string.Empty);

        // Assert
        Assert.StartsWith("INSERT INTO \"Orders\"(\"Id\", \"Customer\", \"Total\") SELECT ", sql);
        Assert.Equal(3, parameters.Length);
        Assert.Equal(new object[] { 4, "Dave", 40 }, parameters.Select(parameter => parameter.Value));
        Assert.All(parameters, parameter => Assert.Contains(parameter.ParameterName, sql));
    }

    [Fact]
    public void MakeUpdateStatementFromDataReader_AssignsEveryReadColumnAndMatchesOnTheKeys()
    {
        // Arrange - the reader overload refers to its parameters by name instead of by position, so
        // the statement it returns names them directly.
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetMergeCommandBuilder();
        using var reader = StatementTestDatabase.OrdersShape([2, "Roberta", 99]).CreateDataReader();
        reader.Read();

        // Act
        var sql = builder.MakeUpdateStatementFromDataReader(reader, "Orders", "Orders",
            new[] { "Id" }, out var parameters);

        // Assert
        Assert.StartsWith("UPDATE \"Orders\" SET ", sql);
        Assert.Contains("\"Customer\"", sql);
        Assert.Contains(" WHERE ", sql);
        Assert.Equal(4, parameters.Length);
    }
}
