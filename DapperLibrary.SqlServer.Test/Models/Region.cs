using System.Collections.Generic;

namespace DapperLibrary.SqlServer.Test.Models;

public class Region
{
    public int RegionId { get; set; }

    public string RegionDescription { get; set; } = null!;

    public virtual ICollection<Territory> Territories { get; } = new List<Territory>();
}
