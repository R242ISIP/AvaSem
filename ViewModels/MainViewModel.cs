using AvaSem.Entities;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;

namespace AvaSem.ViewModels;

public class MainViewModel : ReactiveObject
{
    private readonly User? _currentUser;
    private List<Product> _allProducts = new();

    private string _userFullName = string.Empty;
    public string UserFullName
    {
        get => _userFullName;
        set => this.RaiseAndSetIfChanged(ref _userFullName, value);
    }

    public bool IsFilterVisible { get; }
    public bool IsAdminVisible { get; }

    private List<Product> _products = new();
    public List<Product> Products
    {
        get => _products;
        set => this.RaiseAndSetIfChanged(ref _products, value);
    }

    private Product? _selectedProduct;
    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set => this.RaiseAndSetIfChanged(ref _selectedProduct, value);
    }

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set
        {
            this.RaiseAndSetIfChanged(ref _searchText, value);
            ApplyFilters();
        }
    }

    public List<string> Suppliers { get; private set; } = new();

    private string _selectedSupplier = "Все поставщики";
    public string SelectedSupplier
    {
        get => _selectedSupplier;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedSupplier, value);
            ApplyFilters();
        }
    }

    public List<string> SortOptions { get; } = new()
    {
        "Сортировка: по умолчанию",
        "Количество на складе: по возрастанию",
        "Количество на складе: по убыванию"
    };

    private int _selectedSortIndex;
    public int SelectedSortIndex
    {
        get => _selectedSortIndex;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedSortIndex, value);
            ApplyFilters();
        }
    }

    public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
    public ReactiveCommand<Unit, Unit> AddCommand { get; }
    public ReactiveCommand<Unit, Unit> EditCommand { get; }
    public ReactiveCommand<Unit, Unit> DeleteCommand { get; }

    public Action? OnLogoutAction { get; set; }
    public Action<Product?>? OpenEditWindowAction { get; set; }

    public MainViewModel(User? user, string fullName)
    {
        _currentUser = user;
        UserFullName = fullName;


        IsFilterVisible = user?.RoleId is 1 or 2;
        IsAdminVisible = user?.RoleId == 1;

        LogoutCommand = ReactiveCommand.Create(() => OnLogoutAction?.Invoke());
        AddCommand = ReactiveCommand.Create(() => OpenEditWindowAction?.Invoke(null));
        EditCommand = ReactiveCommand.Create(() =>
        {
            if (IsAdminVisible && SelectedProduct != null)
                OpenEditWindowAction?.Invoke(SelectedProduct);
        });
        DeleteCommand = ReactiveCommand.CreateFromTask(DeleteAsync);

        LoadData();
    }

    public void LoadData()
    {
        try
        {
            using var db = new ObuvappContext();

            var categories = db.Categories.ToDictionary(c => c.CategoryId, c => c.CategoryName ?? "");
            var subcategories = db.Subcategories.ToDictionary(s => s.SubcategoryId ?? 0, s => s.SubcategoryName ?? "");
            var manufacturers = db.Manufacturers.ToDictionary(m => m.ManufacturerId, m => m.ManufacturerName ?? "");
            var suppliers = db.Suppliers.ToDictionary(s => s.SupplierId ?? 0, s => s.SupplierName ?? "");
            var articles = db.Articles.ToDictionary(a => a.ArticleId, a => a.Article1 ?? "");

            Suppliers = new List<string> { "Все поставщики" };
            Suppliers.AddRange(suppliers.Values.Distinct());
            this.RaisePropertyChanged(nameof(Suppliers));

            _allProducts = db.Products.ToList();
            foreach (var p in _allProducts)
            {
                p.CategoryName = categories.GetValueOrDefault(p.CategoryId ?? 0, "");
                p.SubcategoryName = subcategories.GetValueOrDefault(p.SubcategoryId ?? 0, "");
                p.ManufacturerName = manufacturers.GetValueOrDefault(p.ManufacturerId ?? 0, "");
                p.SupplierName = suppliers.GetValueOrDefault(p.SupplierId ?? 0, "");
                p.ArticleCode = articles.GetValueOrDefault(p.ArticleId ?? 0, "");
            }

            ApplyFilters();
        }
        catch (Exception ex)
        {
            UserFullName = $"ОШИБКА БД: {ex.InnerException?.Message ?? ex.Message}";
        }
    }

    private void ApplyFilters()
    {
        IEnumerable<Product> query = _allProducts;

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            string s = SearchText.Trim().ToLower();
            query = query.Where(p =>
                p.CategoryName.ToLower().Contains(s) ||
                p.SubcategoryName.ToLower().Contains(s) ||
                (p.Description?.ToLower().Contains(s) ?? false) ||
                p.ManufacturerName.ToLower().Contains(s) ||
                p.SupplierName.ToLower().Contains(s) ||
                (p.CountSystem?.ToLower().Contains(s) ?? false) ||
                p.ArticleCode.ToLower().Contains(s));
        }

        if (!string.IsNullOrEmpty(SelectedSupplier) && SelectedSupplier != "Все поставщики")
        {
            query = query.Where(p => p.SupplierName == SelectedSupplier);
        }

        if (SelectedSortIndex == 1)
            query = query.OrderBy(p => p.AmountInWarehouse ?? 0);
        else if (SelectedSortIndex == 2)
            query = query.OrderByDescending(p => p.AmountInWarehouse ?? 0);

        Products = query.ToList();
    }

    private async Task DeleteAsync()
    {
        if (SelectedProduct == null)
        {
            await MessageBoxManager.GetMessageBoxStandard("Предупреждение",
                "Выберите товар из списка для удаления.", ButtonEnum.Ok, Icon.Warning).ShowAsync();
            return;
        }

        try
        {
            using var db = new ObuvappContext();

            
            bool isInOrder = db.OrderItems.Any(o => o.ArticleId == SelectedProduct.ArticleId);
            if (isInOrder)
            {
                await MessageBoxManager.GetMessageBoxStandard("Удаление запрещено",
                    "Товар присутствует в заказе и не может быть удален.", ButtonEnum.Ok, Icon.Error).ShowAsync();
                return;
            }

            var confirm = await MessageBoxManager.GetMessageBoxStandard("Подтверждение",
                $"Удалить товар «{SelectedProduct.HeaderTitle}»?", ButtonEnum.YesNo, Icon.Question).ShowAsync();

            if (confirm != ButtonResult.Yes) return;

            var entity = db.Products.FirstOrDefault(p => p.ProductId == SelectedProduct.ProductId);
            if (entity != null)
            {
                if (!string.IsNullOrEmpty(entity.Photo))
                {
                    string imgPath = Path.Combine(AppContext.BaseDirectory, "Images", entity.Photo);
                    if (File.Exists(imgPath)) File.Delete(imgPath);
                }

                db.Products.Remove(entity);
                db.SaveChanges();
                LoadData();
            }
        }
        catch (Exception ex)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка при удалении",
                ex.InnerException?.Message ?? ex.Message, ButtonEnum.Ok, Icon.Error).ShowAsync();
        }
    }
}
