using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Tests.Models;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.SqlServer.Tests;

[Collection("Non-Parallel Collection")]
public class SaveNoModificationsTests
{
    [Fact]
    public async Task WhenNoModificationIsDoneSaveAsyncDoesNotSaves()
    {
        // Prepare
        var book = Book.CreateTestBook();
        var testBooks = new[] { book, Book.CreateTestBook() };
        var table = testBooks.ToDataTable();
        table.TableName = "Books";
        using var context = MockedSqlDapperContext.GetInstance();
        await context.CreateDataTableIfNotExistsAsync(table);
        await context.Operations.SaveDataTableAsync(table);

        // Act
        var result = await context.Operations.SaveAsync(book, "Books");

        // Assert
        Assert.True(0 == result);
    }

    [Fact]
    public async Task WhenNoModificationIsDoneInCollectionSaveAsyncDoesNotSaves()
    {
        // Prepare
        var testBooks = new[] { Book.CreateTestBook(), Book.CreateTestBook() };
        var table = testBooks.ToDataTable();
        table.TableName = "Books";
        using var context = MockedSqlDapperContext.GetInstance();
        await context.CreateDataTableIfNotExistsAsync(table);
        await context.Operations.SaveDataTableAsync(table);

        // Act
        var result = await context.Operations.SaveEnumerableAsync(testBooks, "Books");

        // Assert
        Assert.True(0 == result);
    }

    [Fact]
    public async Task WhenNoModificationIsDoneDeleteAsyncDoesNotSaves()
    {
        // Prepare
        var book = Book.CreateTestBook();
        var testBooks = new[] { book, Book.CreateTestBook() };
        var table = testBooks.ToDataTable();
        table.TableName = "Books";
        using var context = MockedSqlDapperContext.GetInstance();
        await context.CreateDataTableIfNotExistsAsync(table);
        await context.Operations.SaveDataTableAsync(table);

        // Act
        var result = await context.Operations.DeleteAsync(book, "Books");

        // Assert
        Assert.True(1 == result);
    }

    [Fact]
    public async Task WhenNoModificationIsDoneInCollectionDeleteAsyncDoesNotSaves()
    {
        // Prepare
        var testBooks = new[] { Book.CreateTestBook(), Book.CreateTestBook() };
        var table = testBooks.ToDataTable();
        table.TableName = "Books";
        using var context = MockedSqlDapperContext.GetInstance();
        await context.CreateDataTableIfNotExistsAsync(table);
        await context.Operations.SaveDataTableAsync(table);

        // Act
        var result = await context.Operations.DeleteEnumerableAsync(testBooks, "Books");

        // Assert
        Assert.True(2 == result);
    }

}