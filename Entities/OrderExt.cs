using System.ComponentModel.DataAnnotations.Schema;

namespace AvaSem.Entities;

public partial class Order
{
    [NotMapped] public string ArticlesSummary { get; set; } = "";
    [NotMapped] public string PickupAddress { get; set; } = "";
    [NotMapped] public string OrderDateText => OrderDate?.ToString("dd.MM.yyyy") ?? "-";
    [NotMapped] public string DeliveryDateText => DeliveryDate?.ToString("dd.MM.yyyy") ?? "-";
}
