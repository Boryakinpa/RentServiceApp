using System;
using System.Collections.Generic;

namespace RentServiceApp.DBModels;

public partial class Address
{
    public int Id { get; set; }

    public string PostalCode { get; set; } = null!;

    public int? Number { get; set; }

    public int StreetId { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Street Street { get; set; } = null!;
}
