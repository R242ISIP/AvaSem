using Avalonia.Controls;
using Avalonia.Input;
using AvaSem.Entities;
using AvaSem.ViewModels;

namespace AvaSem.Views;

public partial class OrdersWindow : Window
{
    private readonly OrdersViewModel _vm;
    private OrderEditWindow? _editWindow;

    public OrdersWindow(User? user)
    {
        InitializeComponent();
        _vm = new OrdersViewModel(user)
        {
            CloseWindow = Close,
            OpenOrderEditAction = OpenEditWindow
        };
        DataContext = _vm;
    }

    private void OnOrderTapped(object? sender, TappedEventArgs e)
    {
        if (_vm.IsAdminVisible && OrdersList.SelectedItem is Order order)
        {
            OpenEditWindow(order);
        }
    }

    private void OpenEditWindow(Order? order)
    {
        if (_editWindow != null)
        {
            _editWindow.Activate();
            return;
        }

        _editWindow = new OrderEditWindow(order);
        _editWindow.Closed += (_, _) =>
        {
            _editWindow = null;
            _vm.LoadOrders();
        };
        _editWindow.Show(this);
    }
}
