using System;
using DapperLibrary.Attributes;
using Newtonsoft.Json;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

namespace DapperLibrary.SqlServer.Tests.Models;

public class Book
{
    [PrimaryKey]
    public string ISBN13 { get; set; }
    public string Autore { get; set; }
    public string Title { get; set; }
    public string Editore { get; set; }
    public decimal Prezzo { get; set; }
    public int Classifica { get; set; }
    public DateTime DataPubblicazione { get; set; }

    public override string ToString()
    {
        return JsonConvert.SerializeObject(this);
    }

    public static Book CreateTestBook(int seed = 0)
    {
        var random = seed == 0 ? new Random() : new Random(seed);

        return new Book
        {
            ISBN13 = $"{random.Next(100, 999)}-{random.Next(100000000, 999999999)}",
            Autore = $"Autore {random.Next(1, 100)}",
            Title = $"Libro di Test {random.Next(1, 100)}",
            Editore = $"Editore {random.Next(1, 10)}",
            Prezzo = Math.Round((decimal)(random.NextDouble() * 50 + 5), 2),
            Classifica = random.Next(1, 1000),
            DataPubblicazione = DateTime.Today.AddDays(-random.Next(0, 3650)) // within last 10 years
        };
    }
}
