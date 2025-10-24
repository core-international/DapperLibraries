using System.Threading.Tasks;
using DapperLibrary.BaseTypes;
using DapperLibrary.Data.Context;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Test.Models;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class SaveNoModificationsTests
{
    [Fact]
    public async Task WhenNoModificationIsDoneSaveAsyncDoesNotSaves()
    {
        // Prepare
        var book = Book.CreateTestBook();
        var testBooks = new[] { book, Book.CreateTestBook() };
        var table = testBooks.ToDataTable();
        table!.TableName = "Books";
        using var context = MockedSqlDapperContext.GetInstance();
        await context.CreateDataTableIfNotExistsAsync(table);
        await context.SaveDataTableAsync(table);

        // Act
        var result = await context.SaveAsync(book, "Books");

        // Assert
        Assert.True(0 == result);
    }

    [Fact]
    public async Task WhenNoModificationIsDoneInCollectionSaveAsyncDoesNotSaves()
    {
        // Prepare
        var testBooks = new[] { Book.CreateTestBook(), Book.CreateTestBook() };
        var table = testBooks.ToDataTable();
        table!.TableName = "Books";
        using var context = MockedSqlDapperContext.GetInstance();
        await context.CreateDataTableIfNotExistsAsync(table);
        await context.SaveDataTableAsync(table);

        // Act
        var result = await context.SaveAsync(testBooks, "Books");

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
        table!.TableName = "Books";
        using var context = MockedSqlDapperContext.GetInstance();
        await context.CreateDataTableIfNotExistsAsync(table);
        await context.SaveDataTableAsync(table);

        // Act
        var result = await context.DeleteAsync(book, "Books");

        // Assert
        Assert.True(1 == result);
    }

    [Fact]
    public async Task WhenNoModificationIsDoneInCollectionDeleteAsyncDoesNotSaves()
    {
        // Prepare
        var testBooks = new[] { Book.CreateTestBook(), Book.CreateTestBook() };
        var table = testBooks.ToDataTable();
        table!.TableName = "Books";
        using var context = MockedSqlDapperContext.GetInstance();
        await context.CreateDataTableIfNotExistsAsync(table);
        await context.SaveDataTableAsync(table);

        // Act
        var result = await context.DeleteAsync(testBooks, "Books");

        // Assert
        Assert.True(2 == result);
    }

}