using DapperLibrary.StatementBuilder.Tests.Helpers;
using Xunit;

namespace DapperLibrary.StatementBuilder.Tests;

/// <summary>
/// Functional coverage for <see cref="CreateStatementHelper"/>. The statements it builds carry
/// <c>{n}</c> placeholders, so almost every test here runs the generated statement against a real
/// SQLite database and checks what the database ended up holding - a stronger claim than comparing
/// the generated text to a string literal.
/// </summary>
[Collection("Non-Parallel Collection")]
public class CreateStatementHelperTests
{
    [Fact]
    public void CreateSelectStatement_WithNoWhereColumns_SelectsEveryRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();
        var offset = 0;

        // Act
        var sql = helper.CreateSelectStatement("Orders", Array.Empty<string>(), ref offset);
        var selected = db.Query(sql);

        // Assert - no keys were consumed, so the offset a caller would use next is unchanged.
        Assert.Equal(3, selected.Rows.Count);
        Assert.Equal(0, offset);
    }

    [Fact]
    public void CreateSelectStatement_WithAKeyColumn_SelectsOnlyTheMatchingRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();
        var offset = 0;

        // Act
        var sql = helper.CreateSelectStatement("Orders", new[] { "Id" }, ref offset);
        var selected = db.Query(sql, 2);

        // Assert
        Assert.Single(selected.Rows);
        Assert.Equal("Bob", selected.Rows[0]["Customer"]);
    }

    [Fact]
    public void CreateSelectStatement_AdvancesTheOffsetPastTheKeysItConsumed()
    {
        // Arrange - callers chain statements into one batch, so the placeholder numbering has to
        // continue where the previous statement stopped.
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();
        var offset = 5;

        // Act
        var sql = helper.CreateSelectStatement("Orders", new[] { "Id", "Customer" }, ref offset);

        // Assert
        Assert.Equal(7, offset);
        Assert.Contains("{5}", sql);
        Assert.Contains("{6}", sql);
    }

    [Fact]
    public void CreateSelectStatement_WithASelectList_ReturnsOnlyThoseColumns()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();
        var offset = 0;

        // Act
        var sql = helper.CreateSelectStatement("Orders", new[] { "Customer", "Total" },
            Array.Empty<string>(), null!, ref offset);
        var selected = db.Query(sql);

        // Assert
        Assert.Equal(new[] { "Customer", "Total" },
            selected.Columns.Cast<System.Data.DataColumn>().Select(column => column.ColumnName));
        Assert.Equal(3, selected.Rows.Count);
    }

    [Fact]
    public void CreateSelectStatement_WithAComparisonOperator_SelectsTheRowsOnThatSideOfTheValue()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();
        var offset = 0;

        // Act
        var sql = helper.CreateSelectStatement("Orders", new[] { "Total" },
            new[] { Operators.Greater }, ref offset);
        var selected = db.Query(sql, 15);

        // Assert - a comparison other than equality drops the "or both null" arm, because null is
        // never greater than anything.
        Assert.Equal(2, selected.Rows.Count);
        Assert.DoesNotContain("IS NULL", sql);
    }

    [Fact]
    public void CreateSelectStatement_WithANotEqualOperator_AlsoMatchesRowsWhoseValueIsNull()
    {
        // Arrange - "not equal" has to treat a null column as different from a non-null value,
        // which plain SQL inequality would not do.
        using var db = new StatementTestDatabase();
        db.Execute("insert into Orders (Id, Customer, Total) values (4, null, 40)");
        var helper = db.Context.GetCreateStatementHelper();
        var offset = 0;

        // Act
        var sql = helper.CreateSelectStatement("Orders", new[] { "Customer" },
            new[] { Operators.NotEqual }, ref offset);
        var selected = db.Query(sql, "Alice");

        // Assert
        Assert.Equal(3, selected.Rows.Count);
    }

    [Fact]
    public void CreateSelectStatement_WithAnEqualityOnANullValue_MatchesTheNullRow()
    {
        // Arrange - the equality arm is written as "= value OR (column IS NULL AND value IS NULL)"
        // precisely so that looking a null key up finds it.
        using var db = new StatementTestDatabase();
        db.Execute("insert into Orders (Id, Customer, Total) values (4, null, 40)");
        var helper = db.Context.GetCreateStatementHelper();
        var offset = 0;

        // Act
        var sql = helper.CreateSelectStatement("Orders", new[] { "Customer" }, ref offset);
        var selected = db.Query(sql, new object?[] { null });

        // Assert
        Assert.Single(selected.Rows);
        Assert.Equal(4, Convert.ToInt32(selected.Rows[0]["Id"]));
    }

    [Fact]
    public void CreateSelectStatement_ForASchemaQualifiedTable_LeavesTheNameUndelimited()
    {
        // Arrange - delimiting "schema.table" as a single identifier would name a table that does
        // not exist, so a dotted name is passed through as written.
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();
        var offset = 0;

        // Act
        var sql = helper.CreateSelectStatement("main.Orders", Array.Empty<string>(), ref offset);

        // Assert
        Assert.Contains("FROM main.Orders", sql);
        Assert.DoesNotContain("\"", sql);
    }

    [Fact]
    public void CreateDeleteStatement_WithAKeyColumn_DeletesOnlyThatRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();
        var offset = 0;

        // Act
        var sql = helper.CreateDeleteStatement("Orders", new[] { "Id" }, ref offset);
        db.Execute(sql, 2);

        // Assert
        Assert.Equal(2, db.CountOrders());
        Assert.DoesNotContain(2, db.ReadOrders().Rows.Cast<System.Data.DataRow>()
            .Select(row => Convert.ToInt32(row["Id"])));
    }

    [Fact]
    public void CreateDeleteStatement_WithNoKeyColumns_DeletesEveryRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();
        var offset = 0;

        // Act
        var sql = helper.CreateDeleteStatement("Orders", Array.Empty<string>(), ref offset);
        db.Execute(sql);

        // Assert
        Assert.Equal(0, db.CountOrders());
        Assert.DoesNotContain("WHERE", sql);
    }

    [Fact]
    public void CreateDeleteStatement_FromADataTable_KeysTheDeleteOnEveryColumn()
    {
        // Arrange - with no explicit key list the whole row identifies itself, which is how the
        // merge engine deletes rows from a table that declares no primary key.
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();

        // Act
        var sql = helper.CreateDeleteStatement(StatementTestDatabase.OrdersShape());
        db.Execute(sql, 1, "Alice", 10);

        // Assert
        Assert.Equal(2, db.CountOrders());
    }

    [Fact]
    public void CreateDeleteStatement_FromADataTable_WithAnExplicitKeyList_UsesOnlyThoseColumns()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();

        // Act
        var sql = helper.CreateDeleteStatement(StatementTestDatabase.OrdersShape(), new[] { "Id" });
        db.Execute(sql, 3);

        // Assert
        Assert.Equal(2, db.CountOrders());
        Assert.DoesNotContain("Customer", sql);
    }

    [Fact]
    public void CreateUpdateStatement_ChangesOnlyTheKeyedRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();
        var offset = 0;

        // Act
        var sql = helper.CreateUpdateStatement("Orders", new[] { "Id" }, new[] { "Customer" }, ref offset);
        db.Execute(sql, "Roberta", 2);

        // Assert
        var orders = db.ReadOrders();
        Assert.Equal("Alice", orders.Rows[0]["Customer"]);
        Assert.Equal("Roberta", orders.Rows[1]["Customer"]);
    }

    [Fact]
    public void CreateUpdateStatement_FromADataRow_SetsEveryColumnOfTheRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();
        var row = StatementTestDatabase.OrdersShape([2, "Roberta", 99]).Rows[0];
        var offset = 0;

        // Act
        var sql = helper.CreateUpdateStatement(row, "Orders", new[] { "Id" }, ref offset);
        db.Execute(sql, row["Id"], row["Customer"], row["Total"], row["Id"]);

        // Assert
        var updated = db.ReadOrders().Rows[1];
        Assert.Equal("Roberta", updated["Customer"]);
        Assert.Equal(99, Convert.ToInt32(updated["Total"]));
    }

    [Fact]
    public void CreateInsertStatement_FromADataRow_AddsTheRow()
    {
        // Arrange
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();
        var row = StatementTestDatabase.OrdersShape([4, "Dave", 40]).Rows[0];
        var offset = 0;

        // Act
        var sql = helper.CreateInsertStatement(row, "Orders", -1, ref offset, string.Empty);
        db.Execute(sql, row["Id"], row["Customer"], row["Total"]);

        // Assert - three values were consumed, so the next statement in the batch starts at 3.
        Assert.Equal(4, db.CountOrders());
        Assert.Equal(3, offset);
        Assert.Equal("Dave", db.ReadOrders().Rows[3]["Customer"]);
    }

    [Fact]
    public void CreateInsertStatement_FromADataReader_ListsTheReadersColumns()
    {
        // Arrange - this overload builds an "INSERT ... SELECT" whose select list is supplied by the
        // caller, so the assertion is on the shape of the statement rather than on a round trip.
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();
        using var reader = StatementTestDatabase.OrdersShape([1, "Alice", 10]).CreateDataReader();

        // Act
        var sql = helper.CreateInsertStatement(reader, "Orders", string.Empty);

        // Assert
        Assert.StartsWith("INSERT INTO \"Orders\"(\"Id\", \"Customer\", \"Total\") SELECT ", sql);
        Assert.Contains("Id, Customer, Total", sql);
    }

    [Fact]
    public void ArrangeInsertForCounters_OnAnEngineWithoutIdentityInsert_ProducesNothing()
    {
        // Arrange - toggling IDENTITY_INSERT is SQL Server syntax; on any other provider the
        // wrapper has to be empty rather than invalid SQL.
        using var db = new StatementTestDatabase();
        var helper = db.Context.GetCreateStatementHelper();

        // Act
        var returned = helper.ArrangeInsertForCounters("Orders", out var insertSql, true);

        // Assert
        Assert.Equal(string.Empty, insertSql);
        Assert.Equal(string.Empty, returned);
    }
}
