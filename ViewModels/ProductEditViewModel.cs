using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using AvaSem.Entities;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;

namespace AvaSem.ViewModels;

public class ProductEditViewModel : ReactiveObject
{
    private readonly Product? _editingProduct;
    private string? _newImagePath;

    public string WindowTitle => _editingProduct == null
        ? "ООО «Обувь» — Добавление товара"
        : "ООО «Обувь» — Редактирование товара";

    public bool IsEditMode => _editingProduct != null;
    public string ProductIdText => _editingProduct?.ProductId.ToString() ?? "";

    public List<Article> Articles { get; }
    public List<Subcategory> Subcategories { get; }
    public List<Category> Categories { get; }
    public List<Manufacturer> Manufacturers { get; }
    public List<Supplier> Suppliers { get; }

    private Article? _selectedArticle;
    public Article? SelectedArticle { get => _selectedArticle; set => this.RaiseAndSetIfChanged(ref _selectedArticle, value); }

    private Subcategory? _selectedSubcategory;
    public Subcategory? SelectedSubcategory { get => _selectedSubcategory; set => this.RaiseAndSetIfChanged(ref _selectedSubcategory, value); }

    private Category? _selectedCategory;
    public Category? SelectedCategory { get => _selectedCategory; set => this.RaiseAndSetIfChanged(ref _selectedCategory, value); }

    private Manufacturer? _selectedManufacturer;
    public Manufacturer? SelectedManufacturer { get => _selectedManufacturer; set => this.RaiseAndSetIfChanged(ref _selectedManufacturer, value); }

    private Supplier? _selectedSupplier;
    public Supplier? SelectedSupplier { get => _selectedSupplier; set => this.RaiseAndSetIfChanged(ref _selectedSupplier, value); }

    private string _description = string.Empty;
    public string Description { get => _description; set => this.RaiseAndSetIfChanged(ref _description, value); }

    private string _priceText = string.Empty;
    public string PriceText { get => _priceText; set => this.RaiseAndSetIfChanged(ref _priceText, value); }

    private string _countSystem = "шт.";
    public string CountSystem { get => _countSystem; set => this.RaiseAndSetIfChanged(ref _countSystem, value); }

    private string _amountText = "0";
    public string AmountText { get => _amountText; set => this.RaiseAndSetIfChanged(ref _amountText, value); }

    private string _discountText = "0";
    public string DiscountText { get => _discountText; set => this.RaiseAndSetIfChanged(ref _discountText, value); }

    private Bitmap _previewImage;
    public Bitmap PreviewImage { get => _previewImage; set => this.RaiseAndSetIfChanged(ref _previewImage, value); }

    public ReactiveCommand<Unit, Unit> SaveCommand { get; }
    public ReactiveCommand<Unit, Unit> CancelCommand { get; }
    public Action? CloseWindow { get; set; }

    public ProductEditViewModel(Product? product)
    {
        _editingProduct = product;

        using var db = new ObuvappContext();
        Articles = db.Articles.ToList();
        Subcategories = db.Subcategories.ToList();
        Categories = db.Categories.ToList();
        Manufacturers = db.Manufacturers.ToList();
        Suppliers = db.Suppliers.ToList();

        if (product != null)
        {
            SelectedArticle = Articles.FirstOrDefault(a => a.ArticleId == product.ArticleId);
            SelectedSubcategory = Subcategories.FirstOrDefault(s => s.SubcategoryId == product.SubcategoryId);
            SelectedCategory = Categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
            SelectedManufacturer = Manufacturers.FirstOrDefault(m => m.ManufacturerId == product.ManufacturerId);
            SelectedSupplier = Suppliers.FirstOrDefault(s => s.SupplierId == product.SupplierId);

            Description = product.Description ?? "";
            PriceText = (product.Price ?? 0).ToString();
            CountSystem = product.CountSystem ?? "шт.";
            AmountText = (product.AmountInWarehouse ?? 0).ToString();
            DiscountText = (product.Discount ?? 0).ToString();
            _previewImage = product.ImageBitmap;
        }
        else
        {
            _previewImage = new Bitmap(AssetLoader.Open(new Uri("avares://AvaSem/Assets/picture.png")));
        }

        SaveCommand = ReactiveCommand.CreateFromTask(SaveAsync);
        CancelCommand = ReactiveCommand.Create(() => CloseWindow?.Invoke());
    }

    public void SetNewImage(string filePath)
    {
        _newImagePath = filePath;
        PreviewImage = new Bitmap(filePath);
    }

    private async Task SaveAsync()
    {
        if (SelectedArticle == null || SelectedSubcategory == null || SelectedCategory == null ||
            SelectedManufacturer == null || SelectedSupplier == null)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка ввода",
                "Выберите артикул, наименование, категорию, производителя и поставщика.", ButtonEnum.Ok, Icon.Error).ShowAsync();
            return;
        }

        string normPrice = PriceText.Replace(',', '.');
        if (!decimal.TryParse(normPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price < 0)
        {
            await MessageBoxManager.GetMessageBoxStandard("Некорректная цена",
                "Цена не может быть отрицательной.", ButtonEnum.Ok, Icon.Error).ShowAsync();
            return;
        }

        if (!int.TryParse(AmountText, out int amount) || amount < 0)
        {
            await MessageBoxManager.GetMessageBoxStandard("Некорректное количество",
                "Количество на складе должно быть целым неотрицательным числом.", ButtonEnum.Ok, Icon.Error).ShowAsync();
            return;
        }

        if (!int.TryParse(DiscountText, out int discount) || discount < 0 || discount > 100)
        {
            await MessageBoxManager.GetMessageBoxStandard("Некорректная скидка",
                "Скидка должна быть от 0 до 100%.", ButtonEnum.Ok, Icon.Error).ShowAsync();
            return;
        }

        using var db = new ObuvappContext();
        Product entity;

        if (_editingProduct == null)
        {
            int nextId = db.Products.Any() ? db.Products.Max(p => p.ProductId) + 1 : 1;
            entity = new Product { ProductId = nextId };
            db.Products.Add(entity);
        }
        else
        {
            entity = db.Products.First(p => p.ProductId == _editingProduct.ProductId);
        }

        entity.ArticleId = SelectedArticle.ArticleId;
        entity.SubcategoryId = SelectedSubcategory.SubcategoryId;
        entity.CategoryId = SelectedCategory.CategoryId;
        entity.ManufacturerId = SelectedManufacturer.ManufacturerId;
        entity.SupplierId = (int?)SelectedSupplier.SupplierId;
        entity.Description = Description.Trim();
        entity.Price = (int)Math.Round(price); 
        entity.CountSystem = string.IsNullOrWhiteSpace(CountSystem) ? "шт." : CountSystem.Trim();
        entity.AmountInWarehouse = amount;
        entity.Discount = discount;

        if (!string.IsNullOrEmpty(_newImagePath))
        {
            string imagesDir = Path.Combine(AppContext.BaseDirectory, "Images");
            Directory.CreateDirectory(imagesDir);

            if (!string.IsNullOrEmpty(entity.Photo))
            {
                string oldFile = Path.Combine(imagesDir, entity.Photo);
                if (File.Exists(oldFile)) File.Delete(oldFile);
            }

            string newFileName = $"{entity.ProductId}_{Guid.NewGuid():N}.jpg";
            string destPath = Path.Combine(imagesDir, newFileName);

            using var original = new Bitmap(_newImagePath);
            using var resized = original.CreateScaledBitmap(new PixelSize(300, 200));
            resized.Save(destPath);

            entity.Photo = newFileName;
        }

        db.SaveChanges();
        CloseWindow?.Invoke();
    }
}
