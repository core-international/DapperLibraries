using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.BaseTypes;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Test.Models;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class SaveTests
{
    [Fact]
    public async Task WhenAListOfBooksIsModifiedAddedAndRemovingElementsSaveAsyncSavesChanges()
    {
        // Prepare
        var testBook = new[] { Book.CreateTestBook(), Book.CreateTestBook() };
        var table = testBook.ToDataTable();
        table.TableName = "Books";
        table.PrimaryKey = [table.Columns["ISBN13"]!];
        using var context = MockedSqlDapperContext.GetInstance();
        await context.CreateDataTableIfNotExistsAsync(table);
        await context.SaveDataTableAsync(table);

        // Act
        var books = new List<Book> { Book.CreateTestBook() };
        var result = await ((DapperContext)context).LowLevel.SaveUsingCommandTextAsync(books, "select * from Books where ISBN13=@Isbn13", new { testBook.FirstOrDefault()!.ISBN13 }, "Books");

        // Assert
        Assert.True(2 == result);
    }

    [Fact]
    public async Task WhenAListOfBooksIsModifiedAddingAndModifyingElementsSaveAsyncSavesChanges()
    {
        // Prepare
        var secondBook = Book.CreateTestBook();
        var firstBook = Book.CreateTestBook();
        var testBook = new[] { firstBook, secondBook };
        var table = testBook.ToDataTable();
        table.TableName = "Books";
        table.PrimaryKey = [table.Columns["ISBN13"]!];
        using var context = MockedSqlDapperContext.GetInstance();
        await context.CreateDataTableIfNotExistsAsync(table);
        await context.SetDataAsync($"DELETE FROM {context.EncloseInIdentifiers(table.TableName)}");
        await context.SaveDataTableAsync(table);

        // Act
        secondBook.Autore = Guid.NewGuid().ToString();
        var books = new List<Book> { Book.CreateTestBook(), firstBook, secondBook };
        var result = await ((DapperContext)context).LowLevel.SaveUsingCommandTextAsync(books, "select * from Books", null, "Books");

        // Assert
        Assert.True(2 == result);
    }

    [Fact]
    public async Task WhenAListOfBooksIsModifiedAddingRemovingAndModifyingElementsSaveAsyncSavesChanges()
    {
        // Prepare
        var secondBook = Book.CreateTestBook();
        var testBook = new[] { Book.CreateTestBook(), secondBook };
        var table = testBook.ToDataTable();
        table.TableName = "Books";
        table.PrimaryKey = [table.Columns["ISBN13"]!];
        using var context = MockedSqlDapperContext.GetInstance();
        await context.CreateDataTableIfNotExistsAsync(table);
        await context.SetDataAsync($"DELETE FROM {context.EncloseInIdentifiers(table.TableName)}");
        await context.SaveDataTableAsync(table);

        // Act
        secondBook.Autore = Guid.NewGuid().ToString();
        var books = new List<Book> { Book.CreateTestBook(), secondBook };
        var result = await ((DapperContext)context).LowLevel.SaveUsingCommandTextAsync(books, "select * from Books", null, "Books");

        // Assert
        Assert.True(3 == result);
    }
}