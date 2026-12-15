using System;
using System.Collections.Generic;

namespace AvaSem.Entities;

public partial class OrderItem
{
    public int? OrderId { get; set; }

    public int? OrderNum { get; set; }

    public int? ArticleId { get; set; }

    public int? Amount { get; set; }
}
