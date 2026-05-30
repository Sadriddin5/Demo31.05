using System;
using System.Collections.Generic;

namespace Demo.Model;

public partial class Order
{
    public int OrderId { get; set; }

    public string Articul { get; set; } = null!;

    public int Count { get; set; }

    public DateOnly DateOrder { get; set; }

    public DateOnly DateArive { get; set; }

    public int Address { get; set; }

    public string LoginUser { get; set; } = null!;

    public int Code { get; set; }

    public string Status { get; set; } = null!;

    public virtual Address AddressNavigation { get; set; } = null!;

    public virtual Product ArticulNavigation { get; set; } = null!;

    public virtual User LoginUserNavigation { get; set; } = null!;
}
