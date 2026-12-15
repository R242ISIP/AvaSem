using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AvaSem.Entities;

public partial class Order
{
    [Key]
    public int OrderNum { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public int? PickupId { get; set; }

    public int? ClientId { get; set; }

    public int? CodeToReceive { get; set; }

    public string? OrderStatus { get; set; }
}
