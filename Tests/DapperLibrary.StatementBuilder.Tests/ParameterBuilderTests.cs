using System.Data;
using DapperLibrary.StatementBuilder.Tests.Helpers;
using Xunit;

namespace DapperLibrary.StatementBuilder.Tests;

/// <summary>
/// <see cref="ParameterBuilder"/> turns a row - however it is expressed - into the ADO.NET
/// parameters that go with a generated statement. What matters is that every value arrives, in the
/// order the statement expects it, and that the row version tells the data adapter whether the
/// parameter is a new value or an original one used to find the row.
/// </summary>
[Collection("Non-Parallel Collection")]
public class ParameterBuilderTests
{
    private static DataRow DaveRow()
    {
        return StatementTestDatabase.OrdersShape([4, "Dave", 40]).Rows[0];
    }

    [Fact]
    public void MakeInsertParameters_FromADataRow_ReturnsOneParameterPerColumnCarryingItsValue()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetParameterBuilder();

        // Act
        var parameters = builder.MakeInsertParameters(-1, DaveRow(),
            out WritableTuple<string, object>[] columnValues);

        // Assert
        Assert.Equal(3, parameters.Length);
        Assert.Equal(new object[] { 4, "Dave", 40 }, parameters.Select(parameter => parameter.Value));
        Assert.All(parameters, parameter => Assert.Equal(DataRowVersion.Proposed, parameter.SourceVersion));
        Assert.Equal(new[] { "Id", "Customer", "Total" }, columnValues.Select(pair => pair.Item1));
        Assert.Equal(new object[] { 4, "Dave", 40 }, columnValues.Select(pair => pair.Item2));
    }

    [Fact]
    public void MakeInsertParameters_FromADataRow_NamesEachParameterAfterItsColumn()
    {
        // Arrange - the name is what the generated statement refers to, so it has to end in the
        // column name whatever prefix the provider uses.
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetParameterBuilder();

        // Act
        var parameters = builder.MakeInsertParameters(-1, DaveRow(),
            out WritableTuple<string, object>[] _);

        // Assert
        Assert.EndsWith("Id", parameters[0].ParameterName);
        Assert.EndsWith("Customer", parameters[1].ParameterName);
        Assert.EndsWith("Total", parameters[2].ParameterName);
    }

    [Fact]
    public void MakeInsertParameters_FromKeyValuePairs_ReportsTheSameColumnsAndValues()
    {
        // Arrange - the KeyValuePair overload exists for callers that already hold their row that
        // way; it must produce the same parameters as the pair-based one.
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetParameterBuilder();

        // Act
        var parameters = builder.MakeInsertParameters(-1, DaveRow(),
            out KeyValuePair<string, object>[] columnValues);

        // Assert
        Assert.Equal(3, parameters.Length);
        Assert.Equal(new[] { "Id", "Customer", "Total" }, columnValues.Select(pair => pair.Key));
        Assert.Equal(new object[] { 4, "Dave", 40 }, parameters.Select(parameter => parameter.Value));
    }

    [Fact]
    public void MakeInsertParameters_FromValues_CarriesEveryValueThrough()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetParameterBuilder();
        var columnValues = new[]
        {
            new WritableTuple<string, object>("Id", 4),
            new WritableTuple<string, object>("Customer", "Dave")
        };

        // Act
        var parameters = builder.MakeInsertParameters(-1, columnValues,
            Array.Empty<WritableTuple<string, object>>());

        // Assert
        Assert.Equal(2, parameters.Length);
        Assert.Equal(new object[] { 4, "Dave" }, parameters.Select(parameter => parameter.Value));
    }

    [Fact]
    public void MakeInsertParameters_WithExtraFieldValues_AppendsThemAfterTheColumns()
    {
        // Arrange - the extra fields are constants the caller adds to every row, such as a load
        // timestamp; they belong at the end so the column placeholders keep their numbering.
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetParameterBuilder();
        var columnValues = new[]
        {
            new WritableTuple<string, object>("Id", 4),
            new WritableTuple<string, object>("Customer", "Dave")
        };
        var otherFieldValues = new[] { new WritableTuple<string, object>("LoadedOn", "2024-01-01") };

        // Act
        var parameters = builder.MakeInsertParameters(-1, columnValues, otherFieldValues);

        // Assert
        Assert.Equal(3, parameters.Length);
        Assert.EndsWith("LoadedOn", parameters[2].ParameterName);
        Assert.Equal("2024-01-01", parameters[2].Value);
    }

    [Fact]
    public void MakeInsertParameters_FromADataReader_ReadsTheCurrentRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetParameterBuilder();
        using var reader = StatementTestDatabase.OrdersShape([4, "Dave", 40]).CreateDataReader();
        reader.Read();

        // Act
        var parameters = builder.MakeInsertParameters(reader);

        // Assert
        Assert.Equal(3, parameters.Length);
        Assert.Equal(new object[] { 4, "Dave", 40 }, parameters.Select(parameter => parameter.Value));
        Assert.All(parameters, parameter => Assert.Equal(DataRowVersion.Proposed, parameter.SourceVersion));
    }

    [Fact]
    public void MakeDeleteParameters_FromADataRow_ReturnsTheKeysMarkedAsOriginalValues()
    {
        // Arrange - a delete finds its row by the values the row had when it was read, which is what
        // DataRowVersion.Original means to the data adapter.
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetParameterBuilder();

        // Act
        var parameters = builder.MakeDeleteParameters(DaveRow(), new[] { "Id" });

        // Assert
        Assert.Single(parameters);
        Assert.Equal(4, parameters[0].Value);
        Assert.Equal(DataRowVersion.Original, parameters[0].SourceVersion);
        Assert.EndsWith("Id", parameters[0].ParameterName);
    }

    [Fact]
    public void MakeDeleteParameters_FromValues_ReturnsOnlyTheKeyColumns()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetParameterBuilder();
        var columnValues = new[] { new WritableTuple<string, object>("Id", 4) };

        // Act
        var parameters = builder.MakeDeleteParameters(columnValues, new[] { "Id" });

        // Assert
        Assert.Single(parameters);
        Assert.Equal(4, parameters[0].Value);
    }

    [Fact]
    public void MakeDeleteParameters_FromADataReader_TakesTheKeyValuesByName()
    {
        // Arrange - the reader is read by column name here, so the key list does not have to be a
        // prefix of the reader's fields.
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetParameterBuilder();
        using var reader = StatementTestDatabase.OrdersShape([4, "Dave", 40]).CreateDataReader();
        reader.Read();

        // Act
        var parameters = builder.MakeDeleteParameters(reader, new[] { "Total" });

        // Assert
        Assert.Single(parameters);
        Assert.Equal(40, parameters[0].Value);
        Assert.Equal(DataRowVersion.Original, parameters[0].SourceVersion);
    }

    [Fact]
    public void MakeUpdateParameters_FromDataRows_PutsTheNewValuesFirstAndTheKeysLast()
    {
        // Arrange - the generated UPDATE writes its SET list before its WHERE clause, so the
        // parameters have to arrive in that order.
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetParameterBuilder();
        var newValues = StatementTestDatabase.OrdersShape([2, "Roberta", 99]).Rows[0];
        var originalValues = StatementTestDatabase.OrdersShape([2, "Bob", 20]).Rows[0];

        // Act
        var parameters = builder.MakeUpdateParameters(newValues, originalValues, new[] { "Id" });

        // Assert
        Assert.Equal(4, parameters.Length);
        Assert.Equal(new object[] { 2, "Roberta", 99 },
            parameters.Take(3).Select(parameter => parameter.Value));
        Assert.All(parameters.Take(3),
            parameter => Assert.Equal(DataRowVersion.Proposed, parameter.SourceVersion));
        Assert.Equal(2, parameters[3].Value);
        Assert.Equal(DataRowVersion.Original, parameters[3].SourceVersion);
    }

    [Fact]
    public void MakeUpdateParameters_FromExplicitValues_KeepsTheSameOrdering()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetParameterBuilder();

        // Act
        var parameters = builder.MakeUpdateParameters(new[] { "Id" }, new object[] { "Roberta" },
            new[] { "Customer" }, new Dictionary<string, object> { ["Id"] = 2 });

        // Assert
        Assert.Equal(2, parameters.Length);
        Assert.Equal("Roberta", parameters[0].Value);
        Assert.Equal(2, parameters[1].Value);
        Assert.Equal(DataRowVersion.Original, parameters[1].SourceVersion);
    }

    [Fact]
    public void MakeUpdateParameters_FromADataReader_UsesTheRowAsBothTheNewAndTheKeyValues()
    {
        // Arrange - when the source is a reader there is no "before" image, so the same row supplies
        // the SET values and the values the WHERE clause looks the row up by.
        using var db = new StatementTestDatabase();
        var builder = db.Context.GetParameterBuilder();
        using var reader = StatementTestDatabase.OrdersShape([2, "Roberta", 99]).CreateDataReader();
        reader.Read();

        // Act
        var parameters = builder.MakeUpdateParameters(reader, new[] { "Id" });

        // Assert
        Assert.Equal(4, parameters.Length);
        Assert.Equal(new object[] { 2, "Roberta", 99 },
            parameters.Take(3).Select(parameter => parameter.Value));
        Assert.Equal(2, parameters[3].Value);
        Assert.Equal(DataRowVersion.Original, parameters[3].SourceVersion);
    }
}
