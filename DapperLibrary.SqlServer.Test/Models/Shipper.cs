using System.Collections.Generic;

namespace DapperLibrary.SqlServer.Test.Models;

public class Shipper
{
    public int ShipperId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? Phone { get; set; }

    public virtual ICollection<Order> Orders { get; } = new List<Order>();
}
