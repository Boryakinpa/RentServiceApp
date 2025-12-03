using System;
using System.Collections.Generic;

namespace RentServiceApp.DBModels;

public partial class Order
{
    public int Id { get; set; }

    public int EquipmentId { get; set; }

    public int Amount { get; set; }

    public DateTime StartDate { get; set; }

    public int? AddressId { get; set; }

    public int EmployeeId { get; set; }

    public int Code { get; set; }

    public int StatusId { get; set; }

    public virtual Address? Address { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual Equipment Equipment { get; set; } = null!;

    public virtual Status Status { get; set; } = null!;
}
