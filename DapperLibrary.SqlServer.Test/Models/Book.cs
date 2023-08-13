using System;
using Newtonsoft.Json;

namespace DapperLibrary.SqlServer.Test.Models;

public class Book
{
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
}