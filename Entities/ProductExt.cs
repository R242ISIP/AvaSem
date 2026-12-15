using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;

namespace AvaSem.Entities;

public partial class Product
{
    [NotMapped] public string CategoryName { get; set; } = "";
    [NotMapped] public string SubcategoryName { get; set; } = "";
    [NotMapped] public string ManufacturerName { get; set; } = "";
    [NotMapped] public string SupplierName { get; set; } = "";
    [NotMapped] public string ArticleCode { get; set; } = "";

    [NotMapped] public string HeaderTitle => $"{CategoryName} | {SubcategoryName}";
    [NotMapped] public bool HasDiscount => (Discount ?? 0) > 0;
    [NotMapped] public string OriginalPriceText => $"{Price ?? 0:F2} руб.";
    [NotMapped] public string FinalPriceText => $"{(Price ?? 0) * (100 - (Discount ?? 0)) / 100m:F2} руб.";
    [NotMapped] public string DiscountText => $"{Discount ?? 0}%";

    public IBrush RowBackground
    {
        get
        {
            if ((Discount ?? 0) > 15) return Brush.Parse("#2E8B57");
            if ((AmountInWarehouse ?? 0) == 0) return Brush.Parse("#ADD8E6");
            return Brushes.White;
        }
    }

    [NotMapped]
    public Bitmap ImageBitmap
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(Photo))
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Images", Photo);
                if (File.Exists(path)) return new Bitmap(path);
            }
            return new Bitmap(AssetLoader.Open(new Uri("avares://AvaSem/Assets/picture.png")));
        }
    }
}
