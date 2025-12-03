using System;
using System.Collections.Generic;

namespace RentServiceApp.DBModels;

public partial class RentalUnit
{
    public int Id { get; set; }

    public string Unit { get; set; } = null!;

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
}
