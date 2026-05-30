using System;
using System.Collections.Generic;

namespace Demo.Model;

public partial class Address
{
    public int IdPv { get; set; }

    public string Address1 { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
