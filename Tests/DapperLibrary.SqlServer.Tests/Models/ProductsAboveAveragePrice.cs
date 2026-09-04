namespace DapperLibrary.SqlServer.Tests.Models;

public class ProductsAboveAveragePrice
{
    public string ProductName { get; set; } = null!;

    public decimal? UnitPrice { get; set; }
}
