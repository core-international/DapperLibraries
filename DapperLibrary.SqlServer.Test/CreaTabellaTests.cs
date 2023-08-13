using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using DapperLibrary.BaseTypes;
using DapperLibrary.Data.Context;
using DapperLibrary.DbContexts;
using DapperLibrary.MockSqlServer.DbContexts;
using DapperLibrary.SqlServer.Test.Models;
using Xunit;

namespace DapperLibrary.SqlServer.Test;

public class CreaTabellaTests
{
    [Fact]
    public async Task CreaTabella_ShouldAddDecimals()
    {
        // Prepare
        double prezzominimo = 0.0;
        List<Book> list = new List<Book>();
        Book book = new Book()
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

        using IDapperContext dapperContext = MockedSqlDapperContext.GetInstance();
        DataTable dataTable = list.ToDataTable()!;
        dataTable.TableName = "ClassificaFastbook";
        dataTable.Columns["ISBN13"]!.MaxLength = 13;
        dataTable.Columns["Title"]!.MaxLength = 500;
        dataTable.Columns["Autore"]!.MaxLength = 500;
        dataTable.Columns["Editore"]!.MaxLength = 500;
        dataTable.Columns["Prezzo"]!.AllowDBNull = true;
        dataTable.PrimaryKey=[dataTable.Columns["ISBN13"]!];

        //Act
        await dapperContext.CreateTableIfNotExistsAsync("ClassificaFastbook", dataTable, 13, null);
        await dapperContext.DeleteRowsByPrimaryKeysAsync(dataTable, null);
        var n = await dapperContext.SaveDataTableAsync(dataTable);
        await dapperContext.DropTableIfExistsAsync(dataTable);
        
        //Assert
        Assert.Equal(1, n);
    }
}