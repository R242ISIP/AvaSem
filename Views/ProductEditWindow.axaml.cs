using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using AvaSem.Entities;
using AvaSem.ViewModels;

namespace AvaSem.Views;

public partial class ProductEditWindow : Window
{
    private readonly ProductEditViewModel _vm;

    public ProductEditWindow(Product? product)
    {
        InitializeComponent();
        _vm = new ProductEditViewModel(product) { CloseWindow = Close };
        DataContext = _vm;
    }

    private async void OnPickPhotoClick(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите изображение товара",
            AllowMultiple = false,
            FileTypeFilter = new[] { FilePickerFileTypes.ImageAll }
        });

        if (files.Count > 0)
        {
            _vm.SetNewImage(files[0].Path.LocalPath);
        }
    }
}
