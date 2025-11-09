using DapperLibrary.Data.Manipulation;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Tests.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Xunit;
#pragma warning disable

namespace DapperLibrary.SqlServer.Tests;

[Collection("Non-Parallel Collection")]
public class CreateTableTests
{
    [Fact]
    public async Task CreateTable_ShouldAddDecimals()
    {
        // Prepare
        var (dapperContext, dataTable) = await PrepareClassificaFacebookAsync();
        using var context = dapperContext;
        // Act
        await dapperContext.DeleteRowsByPrimaryKeysAsync(dataTable);
        var n = await dapperContext.Operations.SaveDataTableAsync(dataTable);
        await dapperContext.DropTableIfExistsAsync(dataTable);
        
        // Assert
        Assert.Equal(1, n);
    }

    [Fact]
    public async Task CreateTable_ShouldAddMissingColumns()
    {
        // Prepare
        var (dapperContext, baseTable) = await PrepareClassificaFacebookAsync();
        using var context = dapperContext;

        // Create a NEW table based on the original schema
        var dataTable = baseTable.Copy();

        // Add new columns with string-typed data (inference will convert them)
        dataTable.Columns.Add("DecimalColumn", typeof(string));
        dataTable.Columns.Add("BooleanColumn", typeof(string));
        dataTable.Columns.Add("StringColumn", typeof(string));
        dataTable.Columns.Add("DateColumn", typeof(string));

        // Add data to force inference
        var row = dataTable.Rows[0];
        row["DecimalColumn"] = "12.50";
        row["BooleanColumn"] = "true";
        row["StringColumn"] = "hello world";
        row["DateColumn"] = "2024-10-24";

        // Act
        dataTable = dapperContext.AddMissingColumns(dataTable);
        await dapperContext.DropTableIfExistsAsync(dataTable);

        // Assert – schema inference worked
        Assert.Equal(typeof(decimal),
            dataTable.Columns["DecimalColumn"].DataType);

        Assert.Equal(typeof(bool),
            dataTable.Columns["BooleanColumn"].DataType);

        Assert.Equal(typeof(string),
            dataTable.Columns["StringColumn"].DataType);

        Assert.Equal(typeof(DateTime),
            dataTable.Columns["DateColumn"].DataType);
    }


    private static async Task<(IDapperContext dapperContext, DataTable dataTable)> PrepareClassificaFacebookAsync()
    {
        IDapperContext? dapperContext = null;
        try
        {
            var prezzominimo = 0.0;
            var list = new List<Book>();
            var book = new Book
            {
                ISBN13 = "9788867582143",
                DataPubblicazione = new DateTime(2024, 10, 24),
                Prezzo = (decimal)11.40
            };
            if (Convert.ToDouble(book.Prezzo) >= Convert.ToDouble(prezzominimo))
            {
                book.Title = "I promessi sposi";
                book.Autore = "Alessandro Manzoni";
                book.Editore = "Edimedia";
                list.Add(book);
            }

            dapperContext = MockedSqlDapperContext.GetInstance();
            var dataTable = list.ToDataTable();
            dataTable.TableName = "ClassificaFastbook";
            dataTable.Columns["ISBN13"].MaxLength = 13;
            dataTable.Columns["Title"].MaxLength = 500;
            dataTable.Columns["Autore"].MaxLength = 500;
            dataTable.Columns["Editore"].MaxLength = 500;
            dataTable.Columns["Prezzo"].AllowDBNull = true;
            dataTable.PrimaryKey=[dataTable.Columns["ISBN13"]];
            await dapperContext.DropTableIfExistsAsync(dataTable);
            await dapperContext.CreateTableIfNotExistsAsync("ClassificaFastbook", dataTable, 13);
            return (dapperContext, dataTable);
        }
        catch
        {
            dapperContext?.Dispose();
            throw;
        }
    }
}