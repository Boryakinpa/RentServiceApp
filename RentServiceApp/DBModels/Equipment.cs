using System;
using System.Collections.Generic;

namespace RentServiceApp.DBModels;

public partial class Equipment
{
    public int Id { get; set; }

    public string Article { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int RentUnitId { get; set; }

    public decimal Cost { get; set; }

    public int VendorId { get; set; }

    public int ManufacturerId { get; set; }

    public int EquipmentTypeId { get; set; }

    public decimal Discount { get; set; }

    public int Amount { get; set; }

    public string? Description { get; set; }

    public string? PhotoPath { get; set; }

    public virtual EquipmentType EquipmentType { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual RentalUnit RentUnit { get; set; } = null!;

    public virtual Vendor Vendor { get; set; } = null!;
}
