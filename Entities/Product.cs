using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AvaSem.Entities;

public partial class Product
{
    [Key]
    public int ProductId { get; set; }
 
    public int? ArticleId { get; set; }

    public int? SubcategoryId { get; set; }

    public string? CountSystem { get; set; }

    public int? Price { get; set; }

    public int? SupplierId { get; set; }

    public int? ManufacturerId { get; set; }

    public int? CategoryId { get; set; }

    public int? Discount { get; set; }

    public int? AmountInWarehouse { get; set; }

    public string? Description { get; set; }

    public string? Photo { get; set; }
}
