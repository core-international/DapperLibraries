using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Model;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Tests.Models;
using Xunit;

#pragma warning disable CS8604 // Possible null reference argument.

namespace DapperLibrary.SqlServer.Tests;

[Collection("Non-Parallel Collection")]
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
        await context.Operations.SaveDataTableAsync(table);

        // Act
        var books = new List<Book> { Book.CreateTestBook() };
        var result = await ((DapperContext)context).LowLevel.SaveEnumerableUsingCommandTextAsync(books, "select * from Books where ISBN13=@Isbn13", new { testBook.FirstOrDefault()!.ISBN13 }, "Books");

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
        await context.Operations.SetDataAsync($"DELETE FROM {context.DatabaseModel.EncloseInIdentifiers(table.TableName)}");
        await context.Operations.SaveDataTableAsync(table);

        // Act
        secondBook.Autore = Guid.NewGuid().ToString();
        var books = new List<Book> { Book.CreateTestBook(), firstBook, secondBook };
        var result = await ((DapperContext)context).LowLevel.SaveEnumerableUsingCommandTextAsync(books, "select * from Books", null, "Books");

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
        await context.Operations.SetDataAsync($"DELETE FROM {context.DatabaseModel.EncloseInIdentifiers(table.TableName)}");
        await context.Operations.SaveDataTableAsync(table);

        // Act
        secondBook.Autore = Guid.NewGuid().ToString();
        var books = new List<Book> { Book.CreateTestBook(), secondBook };
        var result = await ((DapperContext)context).LowLevel.SaveEnumerableUsingCommandTextAsync(books, "select * from Books", null, "Books");

        // Assert
        Assert.True(3 == result);
    }
}