using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaSem.Entities;
using AvaSem.ViewModels;

namespace AvaSem.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;
    private readonly User? _currentUser;
    private ProductEditWindow? _editWindow;

    public MainWindow(User? user, string fullName)
    {
        InitializeComponent();
        _currentUser = user;
        _vm = new MainViewModel(user, fullName)
        {
            OnLogoutAction = () =>
            {
                new LoginWindow().Show();
                Close();
            },
            OpenEditWindowAction = OpenEditWindow
        };
        DataContext = _vm;
    }

    private void OnProductTapped(object? sender, TappedEventArgs e)
    {
        if (_vm.IsAdminVisible && ProductsList.SelectedItem is Product product)
        {
            OpenEditWindow(product);
        }
    }

    private void OpenEditWindow(Product? product)
    {
        if (_editWindow != null)
        {
            _editWindow.Activate();
            return;
        }

        _editWindow = new ProductEditWindow(product);
        _editWindow.Closed += (_, _) =>
        {
            _editWindow = null;
            _vm.LoadData();
        };
        _editWindow.Show(this);
    }

    private void OnOrdersClick(object? sender, RoutedEventArgs e)
    {
        new OrdersWindow(_currentUser).ShowDialog(this);
    }
}
